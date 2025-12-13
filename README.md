# SynergySpace 🧠

**A brain-surfing notes & publishing platform**

Transform your private notes into an explorable knowledge graph. Take notes with backlinks (Obsidian-style), then publish with one click — letting your audience surf through your interconnected thinking.

[![.NET](https://img.shields.io/badge/.NET-9.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![License](https://img.shields.io/badge/license-MIT-green.svg)](LICENSE)
[![PRs Welcome](https://img.shields.io/badge/PRs-welcome-brightgreen.svg)](CONTRIBUTING.md)

---

## ✨ Features

### 🎯 Killer Features

- **📝 Publish with One Click**: Toggle any note from private → public instantly
- **🔗 Backlinks as Brain Surfing**: Readers navigate your knowledge graph via bidirectional links
- **⚡ Zero Friction**: Your thinking workspace IS your publishing platform

### Current Version: V1 (Monolith Foundation)

- ✅ Private notes with Markdown support
- ✅ Backlink detection with `[[Note Title]]` syntax
- ✅ Bidirectional backlinks (incoming/outgoing)
- ✅ One-click publishing
- ✅ Public note viewing with preserved backlinks
- ✅ User authentication & authorization

### Coming Soon: V2-V4

- 🔐 Subscription tiers (Free/Pro/Team)
- 🚀 Publish quota enforcement
- 📊 Analytics & insights
- 🌐 Custom domains
- 🎨 Graph visualization
- 🔄 Event-driven architecture
- 📈 Production-grade observability

---

## 🏗️ Architecture

**Current:** Monolith (V1)  
**Evolution:** V1 (Monolith) → V2 (Split Services) → V3 (Events + Cache) → V4 (Production)

```
┌─────────────────────────────┐
│    ASP.NET Core MVC App     │
│  ┌─────────────────────┐    │
│  │  Notes  │  Auth     │    │
│  │  CRUD   │  (Identity)│   │
│  ├─────────────────────┤    │
│  │  Backlink Parser    │    │
│  │  Markdown Renderer  │    │
│  └─────────────────────┘    │
│           ↕                  │
│  ┌─────────────────────┐    │
│  │   SQLite Database   │    │
│  │ (Notes, Users, etc) │    │
│  └─────────────────────┘    │
└─────────────────────────────┘
```

**Why monolith first?** Read [ADR-001: Monolith First](docs/adrs/ADR-001-monolith-first.md)

---

## 🚀 Quick Start

### Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download)
- That's it! SQLite is embedded (no server needed)

### Run Locally

```bash
# Clone repository
git clone https://github.com/samsoxu/SynergySpace.git
cd SynergySpace/MainApp

# Restore packages
dotnet restore

# Apply database migrations
dotnet ef database update

# Run application
dotnet run

# Open browser
open https://localhost:5001
```

**First time setup?** See [Local Development Setup](docs/setup/local-development.md)

---

## 📚 Documentation

| Document                                                                                                               | Purpose                                                         |
| ---------------------------------------------------------------------------------------------------------------------- | --------------------------------------------------------------- |
| [System Design (Notion)](https://www.notion.so/SynergySpace-Blog-Notes-System-Design-2c5dc89832ec819b988cd6edb9209325) | Complete product vision, feature matrix, architecture evolution |
| [V1 Checklist](docs/V1-CHECKLIST.md)                                                                                   | Week-by-week implementation plan for V1                         |
| [V1 Architecture Diagrams](docs/diagrams/v1-architecture.md)                                                           | Visual diagrams of V1 monolith structure (6 styles)             |
| [V1 Runbook](docs/runbooks/v1-mainapp.md)                                                                              | Operations guide: running, debugging, troubleshooting           |
| [Local Setup Guide](docs/setup/local-development.md)                                                                   | Get from zero to running locally in 15 min                      |
| [Testing Standards](docs/TESTING.md)                                                                                   | Test pyramid, naming conventions, examples                      |
| [ADR-001](docs/adrs/ADR-001-monolith-first.md)                                                                         | Why we start with a monolith                                    |

**Full documentation:** [/docs](docs/)

---

## 🧪 Testing

```bash
# Run all tests
dotnet test

# Run with coverage
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=opencover

# Run specific test project
dotnet test tests/SynergySpace.UnitTests
```

**Test Coverage Goals:**

- Unit Tests: >80%
- Integration Tests: >60%
- E2E Tests: Critical paths

---

## 🛠️ Tech Stack

### Backend (V1)

- **Framework:** ASP.NET Core 9.0 (MVC)
- **ORM:** Entity Framework Core 9.0
- **Database:** SQLite 3 (file-based, zero config)
- **Authentication:** ASP.NET Identity 9.0
- **Logging:** Microsoft.Extensions.Logging

### Frontend (V1)

- **Views:** Razor Views (.cshtml)
- **Styling:** Bootstrap 5
- **JavaScript:** jQuery + Bootstrap.js
- **Markdown Editor:** SimpleMDE (coming Week 3)

### Future (V2+)

- **Messaging:** RabbitMQ / MassTransit
- **Caching:** Redis
- **Observability:** OpenTelemetry, Serilog
- **Resilience:** Polly

---

## 📖 Learning Journey

This project is a **structured learning path** for distributed systems:

### V1: Fundamentals (Weeks 1-4) 🟡 Current (Week 1/4 Complete)

**Week 1 ✅ Done:** Project setup, ASP.NET Identity, user registration & login  
**Week 2 🚧 Next:** Notes CRUD, Backlink detection  
**Week 3:** Markdown rendering, Publishing  
**Week 4:** Polish, Testing, Documentation

Learn: MVC patterns, EF Core, authentication, graph data modeling

### V2: Service Separation (Weeks 5-8)

Learn: Microservices, JWT auth, API contracts, database boundaries

### V3: Async & Scaling (Weeks 9-12)

Learn: Event-driven architecture, caching, eventual consistency

### V4: Production Engineering (Weeks 13-16)

Learn: Observability, resilience patterns, secrets management

**Progress Tracking:** See [V1 Checklist](docs/V1-CHECKLIST.md)

---

## 🎯 Project Goals

### Primary Goal

**Learn distributed systems** through iterative evolution from monolith → microservices

### Secondary Goals

- Build a portfolio-worthy full-stack application
- Practice real-world software engineering (ADRs, testing, documentation)
- Understand trade-offs between architectures through hands-on experience

### Non-Goals (for now)

- Production launch / real users
- Revenue generation
- Mobile apps

---

## 🤝 Contributing

This is primarily a **learning project**, but suggestions and feedback are welcome!

### How to Contribute

1. **Feedback on architecture decisions:** Open an issue to discuss
2. **Documentation improvements:** PRs welcome
3. **Bug reports:** Open an issue with reproduction steps

### Code of Conduct

Be respectful, constructive, and kind.

---

## 📜 License

MIT License - see [LICENSE](LICENSE) file

---

## 🔗 Links

- **Notion Design Doc:** [System Design](https://www.notion.so/SynergySpace-Blog-Notes-System-Design-2c5dc89832ec819b988cd6edb9209325)
- **Repository:** [github.com/samsoxu/SynergySpace](https://github.com/samsoxu/SynergySpace)
- **Author:** Samuel Erlangga

---

## 📊 Project Status

| Version          | Status         | Completion | Features                               |
| ---------------- | -------------- | ---------- | -------------------------------------- |
| **V1: Monolith** | 🟡 In Progress | Week 1/4   | ✅ Auth, 🚧 Notes CRUD, 🚧 Publishing  |
| V2: Services     | 🔴 Not Started | -          | JWT, License Service, Microservices    |
| V3: Events       | 🔴 Not Started | -          | RabbitMQ, Redis, Event-Driven          |
| V4: Production   | 🔴 Not Started | -          | OpenTelemetry, Polly, Production-Ready |

**Last Updated:** 2025-12-13

---

**Ready to dive in?** Start with the [V1 Checklist](docs/V1-CHECKLIST.md) 🚀

Dual-application .NET 9 architecture with SQLite file-based database storage:

- MainApp (ASP.NET Core MVC): user auth, subscription management, feature gating.
- LicenseServer (ASP.NET Core Web API): license issuance & validation, token revocation, rate limiting.
- Contracts (class library): shared DTOs & enums.

## Projects

| Project         | Purpose                                                |
| --------------- | ------------------------------------------------------ |
| `Contracts`     | Shared records + enums between services                |
| `MainApp`       | End-user web UI, subscription CRUD, JWT issuing        |
| `LicenseServer` | Licensing endpoints, validation logic, revocation list |

## Features Implemented (Scaffold)

- JWT access token generation with subscription tier + enabled features claims.
- Feature gating middleware + attribute (`[RequiresFeature]`).
- License issuance & validation service skeleton.
- Separate EF Core DbContexts (AppDbContext vs LicenseDbContext).

## Database

The application now uses SQLite for persistent file-based storage:

- **MainApp**: `synergy.db` - stores users, subscriptions, and user-subscription relationships
- **LicenseServer**: `license.db` - stores user licenses, access rules, and revoked tokens

Database files are automatically created when the applications start.

## Next Steps

1. Implement subscription CRUD in `MainApp` and expose metadata endpoint consumed by `LicenseServer`.
2. Add refresh token & revocation logic.
3. Consider using EF Core migrations for production deployment.
4. Add tests (JwtService, FeatureGateMiddleware, LicenseService).
5. Introduce caching + rate limiting policies.

## Quick Build

```bash
# Restore & build all projects
dotnet restore
dotnet build SynergySpace.sln
```

## Run (dev)

```bash
# Run MainApp (http://localhost:5000)
dotnet run --project MainApp

# Run LicenseServer (http://localhost:5001) - in a separate terminal
dotnet run --project LicenseServer
```

### Port Configuration

- **MainApp**: http://localhost:5000 (MVC web interface)
- **LicenseServer**: http://localhost:5001 (Web API endpoints)

### Easy Startup

To run both applications simultaneously:

```bash
./start-both.sh
```

This script will:

- Build both projects
- Start both applications on their respective ports
- Show startup status and log locations
- Allow you to stop both with Ctrl+C

---

Generated scaffold for initial development. Adjusted for .NET 9 with SQLite databases and non-conflicting ports.
