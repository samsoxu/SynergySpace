# [Service Name] Runbook

**Service:** [Service Name]  
**Port:** [Port Number]  
**Version:** [V1 | V2 | V3 | V4]  
**Last Updated:** YYYY-MM-DD

---

## Overview

### Purpose

What does this service do? What business capability does it provide?

### Dependencies

| Dependency | Required | Purpose                |
| ---------- | -------- | ---------------------- |
| SQL Server | Yes      | Data persistence       |
| Redis      | No       | Caching (V3+)          |
| RabbitMQ   | No       | Event messaging (V3+)  |
| Auth API   | No       | Token validation (V2+) |

### Key Endpoints

- `GET /health` - Health check
- `GET /swagger` - API documentation (development only)
- [List other key endpoints]

---

## Prerequisites

### Required Software

```bash
# Check versions
dotnet --version  # Required: 8.0+
sqlcmd -?         # SQL Server command-line tools

# Optional (depending on service)
redis-cli --version
docker --version
```

### Environment Setup

#### Option 1: Local SQL Server

Install SQL Server 2022 Developer Edition or SQL Server Express

#### Option 2: Docker

```bash
# Start SQL Server in Docker
docker run -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=YourStrong@Passw0rd" \
  -p 1433:1433 --name sqlserver -d mcr.microsoft.com/mssql/server:2022-latest
```

### Environment Variables

Create `appsettings.Development.json` (git-ignored):

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=SynergySpace_[ServiceName];Trusted_Connection=True;TrustServerCertificate=True"
  },
  "JWT": {
    "Secret": "your-development-secret-key-min-32-chars",
    "Issuer": "SynergySpace",
    "Audience": "SynergySpace",
    "AccessTokenExpirationMinutes": 15,
    "RefreshTokenExpirationDays": 30
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

---

## Running Locally

### Option 1: Visual Studio

1. Open `SynergySpace.sln`
2. Set `[ProjectName]` as startup project (right-click > Set as Startup Project)
3. Press `F5` to run with debugging
4. Navigate to `https://localhost:[port]`

### Option 2: Visual Studio Code

1. Open project folder
2. Install C# extension
3. Press `F5` or use terminal:

```bash
cd [ProjectFolder]
dotnet restore
dotnet run
```

### Option 3: CLI

```bash
cd [ProjectFolder]

# Restore dependencies
dotnet restore

# Apply migrations (first time only)
dotnet ef database update

# Run service
dotnet run

# Or watch mode (auto-reload on changes)
dotnet watch run
```

### Expected Output

```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:5001
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5000
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
```

---

## Testing

### Health Check

```bash
curl http://localhost:5000/health
# Expected: 200 OK
# Response: {"status":"Healthy","timestamp":"2025-12-13T10:00:00Z"}
```

### Swagger UI (Development Only)

Open in browser: `http://localhost:5000/swagger`

Test endpoints directly from Swagger UI:

1. Expand endpoint
2. Click "Try it out"
3. Fill parameters
4. Click "Execute"

### Manual Testing Scenarios

#### Scenario 1: [Feature Name]

**Steps:**

1. [Action 1]
2. [Action 2]
3. [Action 3]

**Expected Result:** [Description]

**How to Verify:**

```sql
-- Check database
SELECT * FROM [Table] WHERE [Condition];
```

---

## Common Issues

### Issue: Database connection fails

**Symptom:**

```
SqlException: Cannot open database "SynergySpace_XXX" requested by the login.
```

**Possible Causes:**

1. SQL Server not running
2. Wrong connection string
3. Database doesn't exist

**Solution:**

```bash
# 1. Check SQL Server is running
# Windows: Check Services for "SQL Server (MSSQLSERVER)"
# Docker: docker ps | grep sqlserver

# 2. Verify connection string in appsettings.Development.json

# 3. Create database and run migrations
dotnet ef database update

# If migrations exist but db is corrupt
dotnet ef database drop
dotnet ef database update
```

---

### Issue: JWT validation fails (401 Unauthorized)

**Symptom:** Protected endpoints return 401 even with token

**Possible Causes:**

1. Token expired (15-minute lifetime)
2. JWT secret mismatch between services
3. Token format incorrect

**Solution:**

```bash
# 1. Check token expiration
# Decode JWT at https://jwt.io
# Look for "exp" claim (Unix timestamp)

# 2. Verify JWT secrets match across services
# Auth API and Notes MVC must have identical JWT:Secret

# 3. Check Authorization header format
curl -H "Authorization: Bearer YOUR_TOKEN_HERE" \
  http://localhost:5000/api/notes

# Not: "Authorization: YOUR_TOKEN"
# Not: "Bearer: YOUR_TOKEN"
```

---

### Issue: EF Core migration errors

**Symptom:**

```
Build failed. Cannot execute migrations.
```

**Solution:**

```bash
# 1. Check for compilation errors first
dotnet build

# 2. If build succeeds, try explicit migration
dotnet ef migrations add InitialCreate --verbose

# 3. If migration exists but update fails
dotnet ef database update --verbose

# 4. Nuclear option: reset database (DELETES ALL DATA)
dotnet ef database drop --force
dotnet ef database update
```

---

### Issue: Port already in use

**Symptom:**

```
System.IO.IOException: Failed to bind to address http://127.0.0.1:5000
```

**Solution:**

```bash
# Find process using port (Linux/Mac)
lsof -i :5000
kill -9 [PID]

# Find process using port (Windows)
netstat -ano | findstr :5000
taskkill /PID [PID] /F

# Or change port in launchSettings.json
```

---

## Debugging

### Enable Verbose Logging

Update `appsettings.Development.json`:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Debug",
      "Microsoft.AspNetCore": "Information",
      "Microsoft.EntityFrameworkCore.Database.Command": "Information"
    }
  }
}
```

This will log all SQL queries executed by EF Core.

### Debug in Visual Studio

1. Set breakpoint (F9) in code
2. Start debugging (F5)
3. Trigger the code path (make HTTP request)
4. Step through code (F10 = step over, F11 = step into)

### Debug HTTP Requests

```bash
# Use curl with verbose output
curl -v http://localhost:5000/api/notes

# Or use Postman/Insomnia for better UI
```

### View Database State

```sql
-- Check recent notes
SELECT TOP 10 Id, Title, IsPublished, CreatedAt
FROM Notes
ORDER BY CreatedAt DESC;

-- Check user's publish quota
SELECT u.Email, pq.PublishedCount, s.PublishQuota
FROM Users u
LEFT JOIN UserSubscriptions us ON u.Id = us.UserId
LEFT JOIN Subscriptions s ON us.SubscriptionId = s.Id
LEFT JOIN PublishQuotaUsage pq ON u.Id = pq.UserId
WHERE u.Email = 'test@example.com';

-- Check backlinks for a note
SELECT
    n1.Title AS SourceNote,
    n2.Title AS TargetNote,
    b.LinkText
FROM Backlinks b
JOIN Notes n1 ON b.SourceNoteId = n1.Id
JOIN Notes n2 ON b.TargetNoteId = n2.Id
WHERE n2.Title = 'My Note Title';
```

---

## Performance Monitoring

### Key Metrics

| Metric                   | Target  | Alert Threshold |
| ------------------------ | ------- | --------------- |
| Response time (p95)      | < 200ms | > 500ms         |
| Error rate               | < 1%    | > 5%            |
| Database connection pool | < 80%   | > 90%           |
| Memory usage             | < 512MB | > 1GB           |

### How to Check (Development)

```bash
# Response time: Check logs
# Look for: "Request finished in XXXms"

# Memory usage
dotnet-counters monitor --process-id [PID]

# Database connections (SQL Server)
SELECT
    DB_NAME(dbid) as DatabaseName,
    COUNT(dbid) as NumberOfConnections,
    loginame as LoginName
FROM sys.sysprocesses
WHERE dbid > 0
GROUP BY dbid, loginame;
```

---

## Data Management

### Seed Test Data

```bash
# Run seed script
dotnet run --project [ProjectName] -- seed

# Or manually via SQL
sqlcmd -S localhost -d SynergySpace_XXX -i scripts/seed-test-data.sql
```

### Backup Database

```bash
# SQL Server
sqlcmd -Q "BACKUP DATABASE [SynergySpace_XXX] TO DISK = 'C:\Backups\backup.bak'"

# Or export via SSMS (SQL Server Management Studio)
```

### Reset Database

```bash
# WARNING: Deletes ALL data
dotnet ef database drop --force
dotnet ef database update
dotnet run -- seed  # Re-seed test data
```

---

## Deployment Checklist

### Pre-Deployment

- [ ] All tests passing (`dotnet test`)
- [ ] Code reviewed
- [ ] Database migration scripts ready
- [ ] Environment variables configured
- [ ] Secrets stored securely (not in appsettings.json)

### Post-Deployment

- [ ] Health check returns 200
- [ ] Database migrations applied successfully
- [ ] Key user flows tested manually
- [ ] Monitor error logs for 1 hour

---

## Emergency Procedures

### Service Down - Quick Restart

```bash
# Docker
docker restart [container-name]

# Systemd (Linux)
sudo systemctl restart synergyspace-[service]

# Windows Service
net stop "SynergySpace [Service]"
net start "SynergySpace [Service]"
```

### Database Locked/Corrupted

```bash
# Kill all connections (SQL Server)
ALTER DATABASE [SynergySpace_XXX] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
ALTER DATABASE [SynergySpace_XXX] SET MULTI_USER;

# If still corrupt, restore from backup
```

### Rollback Deployment

```bash
# Revert to previous version
git checkout [previous-commit]
dotnet build
dotnet run

# Rollback database migrations
dotnet ef database update [previous-migration-name]
```

---

## Contacts

**Primary:** Samuel Erlangga  
**Email:** [your-email]  
**On-Call:** N/A (learning project)

---

## Change Log

| Date       | Change          | Author          |
| ---------- | --------------- | --------------- |
| 2025-12-13 | Initial runbook | Samuel Erlangga |
