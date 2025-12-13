# SynergySpace V1 Runbook

**Service:** MainApp (Monolith)  
**Version:** V1  
**Last Updated:** 2025-12-13  
**Owner:** Samuel Erlangga

---

## 📋 Overview

SynergySpace V1 is a single ASP.NET Core MVC monolith application providing user authentication via ASP.NET Identity and SQLite database.

### Architecture

- **Type:** Monolithic web application
- **Framework:** ASP.NET Core 9.0 MVC
- **Database:** SQLite (embedded, file-based)
- **Authentication:** ASP.NET Identity
- **Port:** 5108 (Development)

---

## 🚀 Prerequisites

### Required Software

- .NET SDK 9.0 or later
- Git
- A code editor (VS Code, Visual Studio, Rider)

### Optional Tools

- SQLite Browser (to view database)
- Postman/curl (for testing)

### Verify Installation

```bash
dotnet --version  # Should show 9.x.x
git --version
```

---

## 🏃 Running Locally

### Option 1: Using .NET CLI (Recommended)

```bash
# Navigate to project root
cd /path/to/SynergySpace

# Run the application
dotnet run --project MainApp/MainApp.csproj

# Output:
# Now listening on: http://localhost:5108
```

### Option 2: Using Visual Studio

1. Open `SynergySpace.sln`
2. Set `MainApp` as startup project
3. Press F5 or click "Run"

### Option 3: Using VS Code

1. Open workspace folder
2. Press F5 (or Ctrl+F5 for no debugging)
3. Select `.NET Core` launch configuration

### Option 4: Watch Mode (Auto-reload on changes)

```bash
cd MainApp
dotnet watch run
```

---

## 🗄️ Database Management

### Database Location

```
MainApp/synergyspace.db
MainApp/synergyspace.db-shm  (shared memory)
MainApp/synergyspace.db-wal  (write-ahead log)
```

### View Database Schema

```bash
# Install sqlite3 if not available
sudo apt-get install sqlite3  # Ubuntu/Debian
brew install sqlite3          # macOS

# Connect to database
cd MainApp
sqlite3 synergyspace.db

# List all tables
.tables

# Show table schema
.schema AspNetUsers

# Query users
SELECT Id, Email, UserName FROM AspNetUsers;

# Exit
.exit
```

### Create New Migration

```bash
cd MainApp
dotnet ef migrations add MigrationName
```

### Apply Migrations

```bash
cd MainApp
dotnet ef database update
```

### Rollback Migration

```bash
# Rollback to previous migration
dotnet ef database update PreviousMigrationName

# Rollback all migrations (reset database)
dotnet ef database update 0
```

### Delete Database (Fresh Start)

```bash
cd MainApp
rm synergyspace.db*
dotnet ef database update  # Recreates from migrations
```

---

## 🧪 Testing

### Run All Tests

```bash
# From solution root
dotnet test
```

### Build Only (No Run)

```bash
cd MainApp
dotnet build
```

### Clean Build Artifacts

```bash
cd MainApp
dotnet clean
```

---

## 📊 Monitoring & Logs

### View Application Logs

Logs are printed to console when running `dotnet run`:

```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5108
info: Microsoft.AspNetCore.Hosting.Diagnostics[1]
      Request starting HTTP/1.1 GET http://localhost:5108/
```

### Log Levels

- **Trace:** Most detailed
- **Debug:** Debugging information
- **Information:** General flow (default)
- **Warning:** Unexpected events
- **Error:** Errors and exceptions
- **Critical:** Critical failures

### Change Log Level

Edit `appsettings.Development.json`:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Debug", // Changed from Information
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

---

## 🔧 Common Issues & Troubleshooting

### Issue 1: Port Already in Use

**Symptom:**

```
System.IO.IOException: Failed to bind to address http://localhost:5108
```

**Solution:**

```bash
# Find process using port 5108
lsof -i :5108  # macOS/Linux
netstat -ano | findstr :5108  # Windows

# Kill the process
kill -9 <PID>  # macOS/Linux
taskkill /PID <PID> /F  # Windows

# Or change port in launchSettings.json
```

---

### Issue 2: Database Connection Error

**Symptom:**

```
SQLite Error 14: 'unable to open database file'
```

**Solution:**

```bash
# Check database file exists
ls -la MainApp/synergyspace.db

# Check file permissions
chmod 644 MainApp/synergyspace.db

# If missing, recreate:
cd MainApp
dotnet ef database update
```

---

### Issue 3: Migration Not Applied

**Symptom:**

```
SQLite Error 1: 'no such table: AspNetUsers'
```

**Solution:**

```bash
cd MainApp
dotnet ef database update
# Should show: "Applying migration '20251213093343_AddIdentitySchema'"
```

---

### Issue 4: Build Fails

**Symptom:**

```
error CS0246: The type or namespace name 'User' could not be found
```

**Solution:**

```bash
# Restore NuGet packages
cd MainApp
dotnet restore

# Clean and rebuild
dotnet clean
dotnet build
```

---

### Issue 5: 404 Not Found on /Auth/Register

**Symptom:** Browser shows 404 error

**Solution:**

1. Check Views folder structure:

   ```
   Views/Auth/Register.cshtml  ✅
   Views/Auth/Login.cshtml     ✅
   ```

2. Verify controller action:

   ```csharp
   public class AuthController : Controller  // Must inherit Controller, not ControllerBase
   {
       public IActionResult Register()
       {
           return View();  // Looks for Views/Auth/Register.cshtml
       }
   }
   ```

3. Restart app:
   ```bash
   # Stop: Ctrl+C
   dotnet run --project MainApp/MainApp.csproj
   ```

---

### Issue 6: User Registration Fails

**Symptom:**

```
Password must have at least one uppercase ('A'-'Z')
```

**Solution:**
Password requirements (configured in `Program.cs`):

- Minimum 8 characters
- At least 1 uppercase letter (A-Z)
- At least 1 lowercase letter (a-z)
- At least 1 digit (0-9)

**Valid Example:** `Password123`

---

### Issue 7: Cannot Login After Registration

**Symptom:** User registered but login fails

**Solution:**

```bash
# Check user was created in database
cd MainApp
sqlite3 synergyspace.db "SELECT Email, EmailConfirmed FROM AspNetUsers;"

# If EmailConfirmed = 0, check Program.cs:
# options.SignIn.RequireConfirmedAccount should be false
```

---

## 🔍 Debugging

### Debug in VS Code

1. Set breakpoint (click left of line number)
2. Press F5
3. Trigger the code path (e.g., submit register form)
4. Inspect variables in Debug panel

### Debug Entity Framework Queries

Add to `appsettings.Development.json`:

```json
{
  "Logging": {
    "LogLevel": {
      "Microsoft.EntityFrameworkCore.Database.Command": "Information"
    }
  }
}
```

This shows SQL queries in console:

```
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (5ms) [Parameters=[], CommandType='Text']
      SELECT "u"."Id", "u"."Email" FROM "AspNetUsers" AS "u"
```

---

## 📦 Environment Configuration

### Development (Local)

File: `appsettings.Development.json`

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=synergyspace.db"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information"
    }
  }
}
```

### Production (Future)

File: `appsettings.Production.json` (to be created)

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=/var/data/synergyspace.db"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Warning"
    }
  }
}
```

---

## 🚨 Emergency Procedures

### App Won't Start

```bash
# 1. Check process isn't already running
ps aux | grep "dotnet run"
# If running: kill -9 <PID>

# 2. Clean and rebuild
cd MainApp
dotnet clean
dotnet restore
dotnet build

# 3. Delete bin/obj folders
rm -rf bin obj
dotnet build

# 4. Try running
dotnet run
```

### Database Corrupted

```bash
# Backup current database
cd MainApp
cp synergyspace.db synergyspace.db.backup

# Delete and recreate
rm synergyspace.db*
dotnet ef database update

# If backup had important data, restore:
mv synergyspace.db.backup synergyspace.db
```

### Complete Reset

```bash
# ⚠️ WARNING: Deletes all data

cd SynergySpace/MainApp

# Delete database
rm synergyspace.db*

# Delete build artifacts
rm -rf bin obj

# Delete migrations (optional, if you want fresh migrations)
rm -rf Migrations

# Restore and rebuild
dotnet restore
dotnet build

# Create fresh migration
dotnet ef migrations add InitialCreate

# Apply migration
dotnet ef database update

# Run app
dotnet run
```

---

## 📝 Key Endpoints

| Endpoint         | Method | Description       | Auth Required |
| ---------------- | ------ | ----------------- | ------------- |
| `/`              | GET    | Home page         | No            |
| `/Auth/Register` | GET    | Registration form | No            |
| `/Auth/Register` | POST   | Create new user   | No            |
| `/Auth/Login`    | GET    | Login form        | No            |
| `/Auth/Login`    | POST   | Authenticate user | No            |
| `/Auth/Logout`   | POST   | Sign out user     | Yes           |
| `/Dashboard`     | GET    | User dashboard    | Yes           |

---

## 🔑 Key Files

| File                                 | Purpose                           |
| ------------------------------------ | --------------------------------- |
| `Program.cs`                         | App configuration, DI, middleware |
| `appsettings.json`                   | Production config                 |
| `appsettings.Development.json`       | Local dev config (git-ignored)    |
| `Controllers/AuthController.cs`      | Authentication logic              |
| `Controllers/DashboardController.cs` | Protected dashboard               |
| `Data/AppDbContext.cs`               | EF Core database context          |
| `Models/User.cs`                     | User entity                       |
| `Models/ViewModels.cs`               | Form models                       |
| `Views/Auth/*.cshtml`                | Login/Register pages              |
| `Views/Shared/_Layout.cshtml`        | Master layout                     |

---

## 📚 Useful Commands Cheat Sheet

```bash
# Run app
dotnet run --project MainApp/MainApp.csproj

# Run with auto-reload
cd MainApp && dotnet watch run

# Build
dotnet build

# Clean
dotnet clean

# Restore packages
dotnet restore

# Create migration
dotnet ef migrations add MigrationName

# Apply migrations
dotnet ef database update

# Rollback migrations
dotnet ef database update PreviousMigrationName

# View migration list
dotnet ef migrations list

# Remove last migration (if not applied)
dotnet ef migrations remove
```

---

## 🆘 Getting Help

1. **Check logs:** Console output when running `dotnet run`
2. **Check errors:** Build errors shown in terminal or IDE
3. **Check database:** Use `sqlite3` to inspect database
4. **Check documentation:** `/docs/` folder
5. **Check ADRs:** `/docs/adrs/` for architectural decisions

---

## 📅 Maintenance Tasks

### Daily (During Development)

- Run app to verify it still works
- Commit changes to Git

### Weekly

- Review and apply EF Core migrations
- Check for .NET/package updates

### Monthly

- Review logs for any repeated warnings
- Check database file size growth

---

**Last Updated:** 2025-12-13  
**Next Review:** After Week 2 (Notes CRUD implementation)
