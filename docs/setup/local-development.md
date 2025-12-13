# Local Development Setup

This guide will get you from zero to running SynergySpace locally in ~15 minutes.

---

## Prerequisites

### 1. Install .NET SDK

**Required Version:** .NET 8.0 or higher

```bash
# Check if installed
dotnet --version

# Should show: 8.0.x
```

**Don't have it?**

- Download from: https://dotnet.microsoft.com/download
- Choose ".NET 8.0 SDK" for your OS

### 2. Database Setup

**Good news: Nothing to install!**

SQLite is file-based and embedded - the database is just a `.db` file in your project folder. No server, no Docker, no configuration needed. EF Core will create it automatically on first run.

**Why SQLite for V1?**

- ✅ Zero setup - works immediately
- ✅ No separate server process
- ✅ Perfect for learning and development
- ✅ Database is just a file (easy to backup/reset)
- ✅ Completely free forever

**Note:** In V2+, we'll explore PostgreSQL/SQL Server for production scenarios as part of the learning journey.

### 3. Install Git

```bash
# Check if installed
git --version

# Don't have it? Download from: https://git-scm.com/downloads
```

### 4. Install Code Editor

**Option A: Visual Studio (Recommended for Windows)**

- Download: https://visualstudio.microsoft.com/vs/community/ (free)
- During install, select "ASP.NET and web development" workload
- Includes SQL Server LocalDB

**Option B: Visual Studio Code (Cross-platform)**

- Download: https://code.visualstudio.com/
- Install extensions:
  - C# (Microsoft)
  - C# Dev Kit (Microsoft)
  - NuGet Package Manager

**Option C: JetBrains Rider**

- Download: https://www.jetbrains.com/rider/
- Free for students/open source, or 30-day trial

---

## Clone Repository

```bash
# Clone the repo
git clone https://github.com/samsoxu/SynergySpace.git
cd SynergySpace
```

---

## Configuration

### 1. Create Local Configuration File

Create `appsettings.Development.json` in the project folder (this file is git-ignored for security):

**For V1 (MainApp):**

```bash
# Create file
cd MainApp
touch appsettings.Development.json  # Linux/Mac
# Or right-click in Visual Studio > Add > New Item > JSON File
```

**Add this content:**

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=synergyspace.db"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning",
      "Microsoft.EntityFrameworkCore.Database.Command": "Information"
    }
  }
}
```

**That's it!** The database file `synergyspace.db` will be created automatically in your project folder when you run migrations.

---

## First Run

### Option 1: Visual Studio

1. **Open Solution:**

   - Double-click `SynergySpace.sln`
   - Or: File > Open > Project/Solution > Select `SynergySpace.sln`

2. **Set Startup Project:**

   - Right-click `MainApp` project in Solution Explorer
   - Select "Set as Startup Project"

3. **Apply Database Migrations:**

   ```
   Tools > NuGet Package Manager > Package Manager Console
   ```

   Run:

   ```powershell
   Update-Database
   ```

4. **Run Application:**

   - Press `F5` (run with debugging)
   - Or `Ctrl+F5` (run without debugging)

5. **Open in Browser:**
   - Should auto-open: `https://localhost:5001`
   - If not, manually navigate there

---

### Option 2: Command Line

```bash
# Navigate to project folder
cd MainApp

# Restore NuGet packages
dotnet restore

# Apply database migrations
dotnet ef database update

# Run application
dotnet run

# Or watch mode (auto-reload on file changes)
dotnet watch run
```

**Expected Output:**

```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:5001
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5000
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
```

**Open in browser:** `https://localhost:5001`

---

## Verify Installation

### 1. Check Home Page

Navigate to: `https://localhost:5001`

Should see: SynergySpace home page

### 2. Check Swagger (API Docs)

Navigate to: `https://localhost:5001/swagger`

Should see: Interactive API documentation

### 3. Register Test User

1. Click "Register" (or navigate to `/Auth/Register`)
2. Fill in:
   - Email: `test@example.com`
   - Password: `Test123!` (must have uppercase, number, special char)
3. Click "Register"
4. Should redirect to dashboard

### 4. Create Test Note

1. Navigate to Dashboard
2. Click "New Note"
3. Fill in:
   - Title: `My First Note`
   - Body: `This is a test note with a [[Second Note]] backlink.`
4. Save
5. Verify note appears in list

### 5. Check Database

```bash
# Connect to database (adjust for your setup)
sqlcmd -S localhost -d SynergySpace -E  # Windows (Trusted Connection)
# Or
docker exec -it sqlserver /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P YourStrong@Passw0rd

# Run query
SELECT COUNT(*) FROM Notes;
GO

# Should show: 1 (or more)
```

---

## Common Setup Issues

### Issue: "Cannot connect to database"

**Solution 1: Check SQL Server is running**

```bash
# Docker
docker ps | grep sqlserver
# If not running:
docker start sqlserver

# Windows Service
# Check Services app for "SQL Server (MSSQLSERVER)"
```

**Solution 2: Verify connection string**

- Check `appsettings.Development.json`
- Verify server name, database name, credentials

**Solution 3: Create database manually**

```bash
dotnet ef database update
```

---

### Issue: "dotnet ef command not found"

**Solution: Install EF Core tools**

```bash
dotnet tool install --global dotnet-ef
```

---

### Issue: "Port 5001 already in use"

**Solution 1: Kill process using port**

```bash
# Linux/Mac
lsof -ti:5001 | xargs kill -9

# Windows
netstat -ano | findstr :5001
taskkill /PID [PID_from_above] /F
```

**Solution 2: Change port**
Edit `Properties/launchSettings.json`:

```json
{
  "applicationUrl": "https://localhost:7001;http://localhost:7000"
}
```

---

### Issue: SSL Certificate Error in Browser

**Solution: Trust development certificate**

```bash
dotnet dev-certs https --trust
```

Click "Yes" when prompted.

---

### Issue: NuGet Restore Fails

**Solution: Clear NuGet cache**

```bash
dotnet nuget locals all --clear
dotnet restore
```

---

## Development Workflow

### 1. Make Code Changes

- Edit files in your IDE
- Save changes

### 2. See Changes

**With `dotnet watch run`:**

- Changes auto-reload (hot reload for C# code)
- Refresh browser to see UI changes

**With Visual Studio:**

- Press `Ctrl+F5` to restart without debugging
- Or stop (Shift+F5) and run again (F5)

### 3. Add Database Changes

**Create migration:**

```bash
dotnet ef migrations add [MigrationName]
# Example: dotnet ef migrations add AddPublishDateToNotes
```

**Apply migration:**

```bash
dotnet ef database update
```

### 4. Run Tests

```bash
dotnet test
```

### 5. Check Code Coverage

```bash
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=opencover
```

---

## IDE Setup Tips

### Visual Studio

**Enable Hot Reload:**

- Debug > Options > Debugging > .NET Hot Reload > Enable Hot Reload

**Useful Extensions:**

- ReSharper (code quality)
- Web Essentials (web dev productivity)
- SQLite/SQL Server Compact Toolbox (database browsing)

**Keyboard Shortcuts:**

- `F5` - Start debugging
- `Ctrl+F5` - Start without debugging
- `F9` - Toggle breakpoint
- `F10` - Step over
- `F11` - Step into

---

### Visual Studio Code

**Recommended Extensions:**

```bash
# Install via command palette (Ctrl+Shift+P > Extensions: Install Extensions)
- C# (Microsoft)
- C# Dev Kit (Microsoft)
- NuGet Package Manager
- REST Client (test APIs without Postman)
- GitLens (enhanced Git)
- Thunder Client (API testing)
```

**Debugging:**

- Create `.vscode/launch.json`:

```json
{
  "version": "0.2.0",
  "configurations": [
    {
      "name": ".NET Core Launch (web)",
      "type": "coreclr",
      "request": "launch",
      "preLaunchTask": "build",
      "program": "${workspaceFolder}/MainApp/bin/Debug/net8.0/MainApp.dll",
      "args": [],
      "cwd": "${workspaceFolder}/MainApp",
      "stopAtEntry": false,
      "serverReadyAction": {
        "action": "openExternally",
        "pattern": "\\bNow listening on:\\s+(https?://\\S+)"
      },
      "env": {
        "ASPNETCORE_ENVIRONMENT": "Development"
      },
      "sourceFileMap": {
        "/Views": "${workspaceFolder}/MainApp/Views"
      }
    }
  ]
}
```

---

## Database Management

### View Database (GUI Tools)

**SQL Server Management Studio (SSMS) - Windows**

- Download: https://aka.ms/ssmsfullsetup
- Connect to: `localhost` (Trusted Connection)

**Azure Data Studio - Cross-platform**

- Download: https://aka.ms/azuredatastudio
- Modern, lightweight alternative to SSMS

**DBeaver - Cross-platform**

- Download: https://dbeaver.io/download/
- Free, supports many databases

### View Database (Command Line)

```bash
# Docker SQL Server
docker exec -it sqlserver /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P YourStrong@Passw0rd

# Windows
sqlcmd -S localhost -d SynergySpace -E

# Common queries
SELECT * FROM Notes;
SELECT * FROM Users;
SELECT * FROM Backlinks;
GO
```

### Reset Database

```bash
# WARNING: Deletes all data
dotnet ef database drop --force
dotnet ef database update
```

---

## Next Steps

Once your local environment is running:

1. **Read the Architecture Decision Records:**

   - [ADR-001: Monolith First](../docs/adrs/ADR-001-monolith-first.md)

2. **Explore the Codebase:**

   - `Controllers/` - HTTP request handlers
   - `Models/` - Entity models
   - `Services/` - Business logic
   - `Data/` - Database context and migrations

3. **Run Tests:**

   ```bash
   dotnet test
   ```

4. **Check API Documentation:**

   - Open: `https://localhost:5001/swagger`

5. **Read Testing Standards:**
   - [Testing Standards](../docs/TESTING.md)

---

## Getting Help

**Issues with setup?**

1. Check this guide again carefully
2. Check [Runbook Template](../docs/runbooks/template.md) for troubleshooting
3. Search error messages online
4. Check .NET documentation: https://learn.microsoft.com/en-us/aspnet/core/

**Ready to build?** See the main [System Design in Notion](https://www.notion.so/SynergySpace-Blog-Notes-System-Design-2c5dc89832ec819b988cd6edb9209325) for the full roadmap!
