# V1 Implementation Checklist

**Version:** V1 - Monolith Foundation  
**Goal:** Build working notes & publishing platform with basic features  
**Timeline:** Weeks 1-4 (16 hours total)  
**Status:** 🟡 Not Started

---

## Week 1: Project Setup & Authentication (4 hours)

### Project Structure ☐

- [x] Create ASP.NET Core MVC project (`dotnet new mvc -n MainApp`)
- [x] Add solution file (`dotnet new sln -n SynergySpace`)
- [x] Add project to solution (`dotnet sln add MainApp/MainApp.csproj`)
- [x] Set up `.gitignore` (use .NET template `dotnet new gitignore`)
- [x] Create initial commit

### Database Setup ☐

- [x] Install EF Core NuGet packages (`dotnet add package ...`):
  - `Microsoft.EntityFrameworkCore.Sqlite`
  - `Microsoft.EntityFrameworkCore.Tools`
  - `Microsoft.EntityFrameworkCore.Design`
- [x] Create `AppDbContext` class
- [x] Configure SQLite connection string in `appsettings.json`: `"Data Source=synergyspace.db"`
- [x] Create `appsettings.Development.json` (git-ignored, same connection string)
- [x] Test connection with initial migration (creates `.db` file automatically)

### Authentication ☐

- [x] Install `Microsoft.AspNetCore.Identity.EntityFrameworkCore`
- [x] Extend `AppDbContext` to inherit from `IdentityDbContext<User>`
- [x] Create `User` model (extends `IdentityUser`)
- [x] Configure Identity in `Program.cs`
- [x] Create initial migration with Identity tables
- [x] Apply migration (`dotnet ef database update`)

### Auth UI ☐

- [x] Create `AuthController`
  - [x] `GET /Auth/Register` - Show registration form
  - [x] `POST /Auth/Register` - Process registration
  - [x] `GET /Auth/Login` - Show login form
  - [x] `POST /Auth/Login` - Process login
  - [x] `POST /Auth/Logout` - Log out user
- [x] Create Razor views:
  - [x] `Views/Auth/Register.cshtml`
  - [x] `Views/Auth/Login.cshtml`
- [x] Add validation messages
- [x] Test: Register → Login → Access dashboard

### Documentation ☐

- [x] Write ADR-001: Monolith First (already exists!)
- [x] Create V1 architecture diagram
- [x] Write V1 runbook
- [x] Update main README

**End of Week 1 Goal:** User can register, login, and see protected dashboard

---

## Week 2: Notes CRUD & Backlink Detection (4 hours)

### Data Models ☐

- [ ] Create `Note` model:

  ```csharp
  public class Note
  {
      public Guid Id { get; set; }
      public Guid UserId { get; set; }
      public string Title { get; set; }
      public string Body { get; set; }  // Markdown
      public bool IsPublished { get; set; }
      public string Slug { get; set; }
      public DateTime CreatedAt { get; set; }
      public DateTime UpdatedAt { get; set; }

      public User User { get; set; }
  }
  ```

- [ ] Create `Tag` model
- [ ] Create `NoteTag` join model
- [ ] Create `Backlink` model:

  ```csharp
  public class Backlink
  {
      public Guid Id { get; set; }
      public Guid SourceNoteId { get; set; }
      public Guid TargetNoteId { get; set; }
      public string LinkText { get; set; }

      public Note SourceNote { get; set; }
      public Note TargetNote { get; set; }
  }
  ```

- [ ] Add DbSets to `AppDbContext`
- [ ] Create migration (`dotnet ef migrations add AddNotesAndBacklinks`)
- [ ] Apply migration

### Backlink Parser ☐

- [ ] Create `BacklinkParser` service class
- [ ] Implement `Parse(string markdown)` method
  - [ ] Use regex to find `[[Note Title]]` patterns
  - [ ] Handle edge cases: nested brackets, empty brackets
  - [ ] Return list of note titles
- [ ] Write unit tests for parser:
  - [ ] Simple backlink
  - [ ] Multiple backlinks
  - [ ] Nested brackets
  - [ ] No backlinks
  - [ ] Invalid syntax

### Notes Controller ☐

- [ ] Create `NotesController`
  - [ ] `GET /Notes` - List user's notes
  - [ ] `GET /Notes/Create` - Show create form
  - [ ] `POST /Notes/Create` - Create note
  - [ ] `GET /Notes/{id}` - View note
  - [ ] `GET /Notes/{id}/Edit` - Show edit form
  - [ ] `POST /Notes/{id}/Edit` - Update note
  - [ ] `POST /Notes/{id}/Delete` - Delete note
- [ ] Add `[Authorize]` attribute (require login)
- [ ] Filter notes by current user only

### Backlink Processing ☐

- [ ] Create `BacklinkService` class
- [ ] Implement `ExtractAndCreateBacklinks(Guid noteId)`:
  - [ ] Parse note body for backlinks
  - [ ] Find or create target notes (create placeholder if doesn't exist)
  - [ ] Create `Backlink` records
  - [ ] Delete old backlinks (when note edited)
- [ ] Call from controller after create/update note

### Notes UI ☐

- [ ] Create Razor views:
  - [ ] `Views/Notes/Index.cshtml` - Note list
  - [ ] `Views/Notes/Create.cshtml` - Create form
  - [ ] `Views/Notes/View.cshtml` - View note
  - [ ] `Views/Notes/Edit.cshtml` - Edit form
- [ ] Add "New Note" button to dashboard
- [ ] Show backlinks section on note view
  - [ ] "Links to" (outgoing links)
  - [ ] "Linked from" (incoming backlinks)

**End of Week 2 Goal:** User can create notes with backlinks, see bidirectional links

---

## Week 3: Markdown & Publishing (4 hours)

### Markdown Rendering ☐

- [ ] Install `Markdig` NuGet package
- [ ] Create `MarkdownService` class
- [ ] Implement `ToHtml(string markdown)` method
- [ ] Configure pipeline (code highlighting, tables, etc.)
- [ ] Sanitize HTML output (prevent XSS)
- [ ] Convert `[[backlinks]]` to clickable links

### Markdown Editor ☐

- [ ] Add JavaScript markdown editor (SimpleMDE or similar)
- [ ] Live preview in edit form
- [ ] Syntax highlighting for backlinks
- [ ] Keyboard shortcuts (Ctrl+B for bold, etc.)

### Publishing Feature ☐

- [ ] Add "Publish" toggle to note view
- [ ] `POST /Notes/{id}/Publish` endpoint
- [ ] Update `IsPublished` field
- [ ] Generate slug from title (URL-friendly):
  ```csharp
  // "My Note Title" → "my-note-title"
  ```
- [ ] Add `PublishedAt` timestamp
- [ ] Show publish status in notes list

### Public View ☐

- [ ] Create `PublicController`
- [ ] `GET /p/{slug}` endpoint (no authentication required)
- [ ] Render published note with Markdown → HTML
- [ ] Show backlinks (only to other published notes)
- [ ] Show "Related Notes" sidebar
- [ ] Add meta tags (title, description for SEO)

### Search ☐

- [ ] Add search box to notes list
- [ ] `GET /Notes?search=query` endpoint
- [ ] Search in title and body
- [ ] Use EF Core `.Where(n => n.Title.Contains(query))`

**End of Week 3 Goal:** User can publish notes, public can view them with backlinks

---

## Week 4: Polish & Testing (4 hours)

### UI/UX Polish ☐

- [ ] Add navigation menu (Home, Dashboard, My Notes)
- [ ] Add layout styles (use Bootstrap or Tailwind)
- [ ] Make responsive (mobile-friendly)
- [ ] Add loading indicators
- [ ] Add success/error toast messages
- [ ] Add confirmation dialogs (delete note)

### Error Handling ☐

- [ ] Add global exception handler
- [ ] Create error view (`Views/Shared/Error.cshtml`)
- [ ] Log errors to console (structured logging)
- [ ] Show user-friendly error messages

### Validation ☐

- [ ] Note title: Required, max 500 chars
- [ ] Note body: Required, max 50,000 chars
- [ ] Email: Valid format
- [ ] Password: Min 8 chars, uppercase, number, special char

### Unit Tests ☐

- [ ] `BacklinkParserTests` (done in Week 2)
- [ ] `MarkdownServiceTests`
- [ ] `SlugGeneratorTests`
- [ ] `NoteValidationTests`
- [ ] Target: >70% code coverage

### Integration Tests ☐

- [ ] `NotesControllerTests`
  - [ ] Create note
  - [ ] Update note
  - [ ] Delete note
  - [ ] Publish note
- [ ] Use in-memory database or test containers
- [ ] Test backlink creation

### E2E Test ☐

- [ ] Complete user flow:
  1. Register
  2. Login
  3. Create note with backlink
  4. Publish note
  5. View as public user
- [ ] Use `WebApplicationFactory`

### Documentation ☐

- [ ] Update README with "Getting Started"
- [ ] Add screenshots to README
- [ ] Document environment variables
- [ ] Create V1 runbook with troubleshooting

### Deployment Prep ☐

- [ ] Add health check endpoint (`/health`)
- [ ] Add Swagger for API docs
- [ ] Set up logging (Serilog)
- [ ] Test in production mode locally
- [ ] (Optional) Deploy to Azure/Heroku/Railway

**End of Week 4 Goal:** Production-ready V1 with tests and documentation

---

## V1 Feature Completeness Criteria

### Must Have ✅

- [ ] User registration and login
- [ ] Create, read, update, delete notes
- [ ] Markdown support in notes
- [ ] Backlink detection with `[[Note Title]]` syntax
- [ ] Bidirectional backlinks display
- [ ] Publish/unpublish notes
- [ ] Public view for published notes
- [ ] Search notes by title/content

### Nice to Have (If Time Permits) 🎁

- [ ] Tags for notes
- [ ] Filter notes by tag
- [ ] Graph view of backlinks
- [ ] Export note as Markdown file
- [ ] Dark mode
- [ ] Rich text editor (WYSIWYG alternative to Markdown)

### Explicitly Out of Scope (Save for V2) 🚫

- [ ] Subscription tiers (Free/Pro/Team)
- [ ] Publish quota limits
- [ ] JWT tokens
- [ ] Separate Auth API
- [ ] Custom domains
- [ ] Analytics

---

## Testing Checklist

### Manual Testing Scenarios

1. **Registration Flow:**

   - [ ] Register with valid email/password → Success
   - [ ] Register with duplicate email → Error
   - [ ] Register with weak password → Error

2. **Login Flow:**

   - [ ] Login with correct credentials → Success
   - [ ] Login with wrong password → Error
   - [ ] Logout → Redirects to home

3. **Notes Flow:**

   - [ ] Create note → Appears in list
   - [ ] Edit note → Changes saved
   - [ ] Delete note → Removed from list
   - [ ] Create note with backlink → Backlink created
   - [ ] View note → Shows incoming/outgoing links

4. **Publishing Flow:**

   - [ ] Publish note → Status changes
   - [ ] View public URL → Note visible
   - [ ] Unpublish note → Public URL returns 404

5. **Search Flow:**
   - [ ] Search by title → Finds note
   - [ ] Search by content → Finds note
   - [ ] Search with no results → Shows message

### Automated Test Coverage

- [ ] Unit tests: >80% coverage
- [ ] Integration tests: Key controllers tested
- [ ] E2E test: Main user flow working

---

## Definition of Done (V1)

A feature is "done" when:

- [ ] Code written and working locally
- [ ] Unit tests written (if applicable)
- [ ] Manual testing completed
- [ ] Code committed to Git
- [ ] No compiler warnings
- [ ] Error handling implemented
- [ ] User-facing text is clear

V1 is "done" when:

- [ ] All "Must Have" features complete
- [ ] All tests passing
- [ ] Documentation updated (README, ADRs, runbook)
- [ ] Deployed and accessible (or deployable)
- [ ] Can demo to someone without explanation

---

## Post-V1 Review Questions

After completing V1, answer these to prepare for V2:

### Domain Understanding

1. Do we understand what notes, backlinks, and publishing mean in our domain?
2. What's the hardest part of the data model to change?
3. What assumptions did we make that might not hold later?

### Performance

1. How does the app perform with 100 notes? 1,000 notes?
2. What queries are slow?
3. Where would caching help?

### Architecture

1. If we had to split this into services, where would we draw boundaries?
2. What parts of the code are tightly coupled?
3. What would be hard to scale horizontally?

### Learning

1. What .NET/C# concepts did we learn?
2. What was harder than expected?
3. What would we do differently if starting over?

**These answers will inform ADR-002 (When to Split Services) for V2!**

---

## Resources

- [ADR-001: Monolith First](../docs/adrs/ADR-001-monolith-first.md)
- [Local Development Setup](../docs/setup/local-development.md)
- [Testing Standards](../docs/TESTING.md)
- [System Design (Notion)](https://www.notion.so/SynergySpace-Blog-Notes-System-Design-2c5dc89832ec819b988cd6edb9209325)

---

**Ready to start? Begin with Week 1 tasks!** 🚀
