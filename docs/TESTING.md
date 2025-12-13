# Testing Standards

**Purpose:** Define testing strategy and conventions for SynergySpace  
**Last Updated:** 2025-12-13

---

## Testing Philosophy

> **Automated tests ARE your test documentation.**  
> Write self-documenting test names instead of separate test case documents.

### Test Pyramid Strategy

```
         /\
        /  \  E2E Tests (10%)
       /____\  Few, slow, expensive
      /      \ Integration Tests (20%)
     /________\ More, medium speed
    /          \ Unit Tests (70%)
   /____________\ Many, fast, cheap
```

**Why this distribution?**

- **Unit tests:** Fast feedback, easy to debug, high coverage
- **Integration tests:** Verify components work together (DB, HTTP clients)
- **E2E tests:** Verify critical user flows work end-to-end

---

## Test Naming Convention

### Format

```
MethodName_Scenario_ExpectedBehavior
```

### Examples

#### ✅ Good - Self-Documenting

```csharp
[Fact]
public async Task PublishNote_WhenProUserExceedsQuota_ShouldReturn403Forbidden()

[Fact]
public async Task PublishNote_WhenProUserHasQuotaAvailable_ShouldPublishAndDecrementQuota()

[Fact]
public async Task ParseBacklinks_WhenTextContainsMultipleBrackets_ShouldExtractAllLinks()

[Fact]
public async Task Login_WhenPasswordIsIncorrect_ShouldReturn401WithErrorMessage()
```

#### ❌ Bad - Requires Separate Documentation

```csharp
[Fact]
public async Task Test1()  // What does this test?

[Fact]
public async Task TestPublish()  // What scenario? What's expected?

[Fact]
public async Task QuotaTest()  // Too vague
```

---

## Test Structure (AAA Pattern)

### Arrange - Act - Assert

```csharp
[Fact]
public async Task PublishNote_WhenProUserExceedsQuota_ShouldReturn403Forbidden()
{
    // Arrange: Set up test data and dependencies
    var user = CreateProUser(quotaUsed: 100, quotaLimit: 100);
    var note = CreateNote(userId: user.Id, isPublished: false);

    // Act: Execute the code under test
    var response = await _client.PatchAsync($"/api/notes/{note.Id}/publish");

    // Assert: Verify expected behavior
    Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    var error = await response.Content.ReadFromJsonAsync<ErrorResponse>();
    Assert.Contains("quota exceeded", error.Message.ToLower());
    Assert.Contains("upgrade to Team", error.Message);
}
```

### Tips

- **One assert per test** (or related asserts for same behavior)
- **Clear variable names:** `userWithExpiredToken`, not `user1`
- **Helper methods** for repeated setup: `CreateProUser()`, `CreateNote()`

---

## Unit Tests (70% of tests)

### What to Test

- **Pure business logic** (no I/O, no dependencies)
- **Algorithms and calculations**
- **Data transformations**
- **Validation logic**

### Example: Backlink Parser

```csharp
public class BacklinkParserTests
{
    [Fact]
    public void Parse_WhenTextContainsSimpleBacklink_ShouldExtractTitle()
    {
        // Arrange
        var markdown = "This references [[My Other Note]].";

        // Act
        var backlinks = BacklinkParser.Parse(markdown);

        // Assert
        Assert.Single(backlinks);
        Assert.Equal("My Other Note", backlinks[0]);
    }

    [Fact]
    public void Parse_WhenTextContainsMultipleBacklinks_ShouldExtractAll()
    {
        // Arrange
        var markdown = "See [[Note 1]] and [[Note 2]] for details.";

        // Act
        var backlinks = BacklinkParser.Parse(markdown);

        // Assert
        Assert.Equal(2, backlinks.Count);
        Assert.Contains("Note 1", backlinks);
        Assert.Contains("Note 2", backlinks);
    }

    [Fact]
    public void Parse_WhenTextContainsNestedBrackets_ShouldHandleCorrectly()
    {
        // Arrange
        var markdown = "See [[Note [Draft]]] for WIP content.";

        // Act
        var backlinks = BacklinkParser.Parse(markdown);

        // Assert
        Assert.Single(backlinks);
        Assert.Equal("Note [Draft]", backlinks[0]);
    }

    [Fact]
    public void Parse_WhenTextContainsNoBacklinks_ShouldReturnEmptyList()
    {
        // Arrange
        var markdown = "This is just regular text.";

        // Act
        var backlinks = BacklinkParser.Parse(markdown);

        // Assert
        Assert.Empty(backlinks);
    }

    [Theory]
    [InlineData("[[]]")]           // Empty brackets
    [InlineData("[ [Note] ]")]     // Spaces between brackets
    [InlineData("[Note]")]         // Single brackets
    public void Parse_WhenTextContainsInvalidSyntax_ShouldNotExtract(string markdown)
    {
        // Act
        var backlinks = BacklinkParser.Parse(markdown);

        // Assert
        Assert.Empty(backlinks);
    }
}
```

### Tips for Unit Tests

- **No database:** Use in-memory data structures
- **No HTTP calls:** Mock external dependencies
- **Fast:** Should run in milliseconds
- **Isolated:** One test's failure shouldn't affect others

---

## Integration Tests (20% of tests)

### What to Test

- **Database interactions** (EF Core queries)
- **Service-to-service communication** (HTTP clients)
- **Authentication flows**
- **Full controller actions with dependencies**

### Setup: Test Containers

Use Docker containers for real dependencies (SQL Server, Redis)

```csharp
public class NoteRepositoryIntegrationTests : IAsyncLifetime
{
    private readonly SqlContainer _sqlContainer;
    private AppDbContext _dbContext;

    public NoteRepositoryIntegrationTests()
    {
        _sqlContainer = new SqlContainerBuilder()
            .WithImage("mcr.microsoft.com/mssql/server:2022-latest")
            .Build();
    }

    public async Task InitializeAsync()
    {
        await _sqlContainer.StartAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlServer(_sqlContainer.GetConnectionString())
            .Options;

        _dbContext = new AppDbContext(options);
        await _dbContext.Database.MigrateAsync();
    }

    public async Task DisposeAsync()
    {
        await _dbContext.DisposeAsync();
        await _sqlContainer.DisposeAsync();
    }

    [Fact]
    public async Task CreateNote_ShouldPersistToDatabase()
    {
        // Arrange
        var repo = new NoteRepository(_dbContext);
        var note = new Note
        {
            UserId = Guid.NewGuid(),
            Title = "Test Note",
            Body = "Test content",
            IsPublished = false
        };

        // Act
        await repo.CreateAsync(note);

        // Assert
        var saved = await _dbContext.Notes.FirstOrDefaultAsync(n => n.Id == note.Id);
        Assert.NotNull(saved);
        Assert.Equal("Test Note", saved.Title);
    }

    [Fact]
    public async Task CreateNoteWithBacklinks_ShouldCreateBacklinkRecords()
    {
        // Arrange
        var repo = new NoteRepository(_dbContext);
        var targetNote = new Note { Title = "Target Note", UserId = Guid.NewGuid() };
        await repo.CreateAsync(targetNote);

        var sourceNote = new Note
        {
            UserId = targetNote.UserId,
            Title = "Source Note",
            Body = "See [[Target Note]] for details"
        };

        // Act
        await repo.CreateAsync(sourceNote);
        await repo.ExtractAndCreateBacklinksAsync(sourceNote.Id);

        // Assert
        var backlinks = await _dbContext.Backlinks
            .Where(b => b.SourceNoteId == sourceNote.Id)
            .ToListAsync();

        Assert.Single(backlinks);
        Assert.Equal(targetNote.Id, backlinks[0].TargetNoteId);
    }
}
```

### Alternative: In-Memory Database (Faster but Less Realistic)

```csharp
var options = new DbContextOptionsBuilder<AppDbContext>()
    .UseInMemoryDatabase(databaseName: "TestDb")
    .Options;

var dbContext = new AppDbContext(options);
```

**Trade-off:**

- ✅ Faster (no Docker startup)
- ❌ Doesn't test real SQL Server behavior (transactions, constraints, etc.)

---

## E2E Tests (10% of tests)

### What to Test

- **Critical user flows** (registration → login → publish note)
- **Cross-service interactions** (V2+: Notes MVC → Auth API)
- **Full request/response cycles**

### Setup: WebApplicationFactory

```csharp
public class PublishNoteE2ETests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public PublishNoteE2ETests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task PublishNote_FullFlow_ShouldSucceed()
    {
        // Arrange: Register user
        var registerResponse = await _client.PostAsJsonAsync("/api/auth/register", new
        {
            Email = "test@example.com",
            Password = "SecurePass123!"
        });
        Assert.Equal(HttpStatusCode.Created, registerResponse.StatusCode);

        // Arrange: Login to get token
        var loginResponse = await _client.PostAsJsonAsync("/api/auth/login", new
        {
            Email = "test@example.com",
            Password = "SecurePass123!"
        });
        var loginResult = await loginResponse.Content.ReadFromJsonAsync<LoginResponse>();
        var token = loginResult.AccessToken;

        // Arrange: Create note
        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        var createNoteResponse = await _client.PostAsJsonAsync("/api/notes", new
        {
            Title = "My First Note",
            Body = "This is content with [[Another Note]] backlink"
        });
        var note = await createNoteResponse.Content.ReadFromJsonAsync<NoteResponse>();

        // Act: Publish note
        var publishResponse = await _client.PatchAsync(
            $"/api/notes/{note.Id}/publish", null);

        // Assert: Note published successfully
        Assert.Equal(HttpStatusCode.OK, publishResponse.StatusCode);
        var publishResult = await publishResponse.Content.ReadFromJsonAsync<PublishResponse>();
        Assert.True(publishResult.IsPublished);
        Assert.NotNull(publishResult.PublishedUrl);

        // Assert: Can access published note
        var publicNoteResponse = await _client.GetAsync(publishResult.PublishedUrl);
        Assert.Equal(HttpStatusCode.OK, publicNoteResponse.StatusCode);
    }
}
```

---

## Test Organization

### Folder Structure

```
/tests
  /SynergySpace.UnitTests
    /Services
      BacklinkParserTests.cs
      LicenseServiceTests.cs
    /Models
      NoteTests.cs
      UserTests.cs
    /Validators
      NoteValidatorTests.cs

  /SynergySpace.IntegrationTests
    /Controllers
      NotesControllerTests.cs
      AuthControllerTests.cs
    /Repositories
      NoteRepositoryTests.cs
      UserRepositoryTests.cs
    /Infrastructure
      DatabaseFixture.cs          # Shared test container setup

  /SynergySpace.E2ETests
    /Scenarios
      UserRegistrationFlowTests.cs
      PublishNoteFlowTests.cs
      SubscriptionUpgradeFlowTests.cs
    /Infrastructure
      WebAppFactory.cs            # Custom factory with test config
```

---

## Test Coverage Goals

| Test Type             | Coverage Goal       | Why                                |
| --------------------- | ------------------- | ---------------------------------- |
| **Unit Tests**        | > 80%               | Core business logic must be tested |
| **Integration Tests** | > 60%               | Key data flows tested              |
| **E2E Tests**         | Critical paths only | 3-5 main user journeys             |

### How to Measure

```bash
# Generate coverage report
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=opencover

# View report (install coverlet.console tool)
dotnet tool install --global coverlet.console
reportgenerator -reports:coverage.opencover.xml -targetdir:coverage-report
```

---

## Running Tests

### Run All Tests

```bash
dotnet test
```

### Run Specific Test Project

```bash
dotnet test tests/SynergySpace.UnitTests
```

### Run Specific Test Class

```bash
dotnet test --filter "FullyQualifiedName~BacklinkParserTests"
```

### Run Specific Test Method

```bash
dotnet test --filter "FullyQualifiedName~PublishNote_WhenProUserExceedsQuota_ShouldReturn403Forbidden"
```

### Run with Verbose Output

```bash
dotnet test --logger "console;verbosity=detailed"
```

---

## CI/CD Integration

### GitHub Actions Workflow

```yaml
name: Tests

on: [push, pull_request]

jobs:
  test:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v3

      - name: Setup .NET
        uses: actions/setup-dotnet@v3
        with:
          dotnet-version: 8.0.x

      - name: Restore dependencies
        run: dotnet restore

      - name: Build
        run: dotnet build --no-restore

      - name: Run Unit Tests
        run: dotnet test tests/SynergySpace.UnitTests --no-build --verbosity normal

      - name: Run Integration Tests
        run: dotnet test tests/SynergySpace.IntegrationTests --no-build --verbosity normal

      - name: Run E2E Tests
        run: dotnet test tests/SynergySpace.E2ETests --no-build --verbosity normal
```

---

## Best Practices

### Do's ✅

- **Write tests first** for new features (TDD when appropriate)
- **One logical assertion per test** (or closely related asserts)
- **Clear test names** that describe scenario and expectation
- **Fast unit tests** (< 100ms each)
- **Isolated tests** (no shared state between tests)
- **Test edge cases** (null, empty, boundaries, errors)

### Don'ts ❌

- **Don't test framework code** (EF Core, ASP.NET Core internals)
- **Don't write brittle tests** that break on UI changes
- **Don't use Thread.Sleep** (use async properly)
- **Don't test private methods directly** (test through public API)
- **Don't commit failing tests** (fix or skip with `[Fact(Skip = "Reason")]`)

---

## Test Data Management

### Use Test Builders

```csharp
public class TestDataBuilder
{
    public static User CreateUser(string email = "test@example.com")
    {
        return new User
        {
            Id = Guid.NewGuid(),
            Email = email,
            PasswordHash = "hashed-password",
            CreatedAt = DateTime.UtcNow
        };
    }

    public static Note CreateNote(
        Guid? userId = null,
        string title = "Test Note",
        bool isPublished = false)
    {
        return new Note
        {
            Id = Guid.NewGuid(),
            UserId = userId ?? Guid.NewGuid(),
            Title = title,
            Body = "Test content",
            IsPublished = isPublished,
            CreatedAt = DateTime.UtcNow
        };
    }
}
```

### Use Fixtures for Shared Setup

```csharp
public class DatabaseFixture : IAsyncLifetime
{
    public AppDbContext DbContext { get; private set; }

    public async Task InitializeAsync()
    {
        // Setup database
        DbContext = CreateDbContext();
        await DbContext.Database.MigrateAsync();
    }

    public async Task DisposeAsync()
    {
        await DbContext.Database.EnsureDeletedAsync();
        await DbContext.DisposeAsync();
    }
}

public class MyTests : IClassFixture<DatabaseFixture>
{
    private readonly DatabaseFixture _fixture;

    public MyTests(DatabaseFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task MyTest()
    {
        // Use _fixture.DbContext
    }
}
```

---

## Troubleshooting Tests

### Tests Fail Randomly

**Cause:** Shared state, timing issues, or external dependencies

**Solution:**

- Ensure tests are isolated (no shared static variables)
- Use `Task.Delay` instead of `Thread.Sleep`
- Mock external dependencies (HTTP, file system)

### Tests Are Slow

**Cause:** Too many E2E tests, database operations, or network calls

**Solution:**

- Move logic to unit tests where possible
- Use in-memory database for simple integration tests
- Run integration/E2E tests in parallel: `dotnet test --parallel`

### Tests Fail in CI but Pass Locally

**Cause:** Environment differences (timezone, file paths, dependencies)

**Solution:**

- Use UTC for all dates: `DateTime.UtcNow`
- Use relative paths or environment variables
- Run tests in Docker locally to match CI environment

---

## Resources

- [xUnit Documentation](https://xunit.net/)
- [Test Containers for .NET](https://dotnet.testcontainers.org/)
- [Martin Fowler - Test Pyramid](https://martinfowler.com/bliki/TestPyramid.html)
- [Microsoft - Testing in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/test/)
