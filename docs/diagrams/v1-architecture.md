# V1 Architecture Diagrams

## Option 1: Simple Mermaid Diagram (Renders in GitHub)

```mermaid
graph TB
    User[👤 User Browser]

    subgraph "ASP.NET Core MVC App (Port 5108)"
        Controllers[Controllers<br/>Auth, Dashboard]
        Views[Razor Views<br/>.cshtml files]
        Identity[ASP.NET Identity<br/>Authentication]
        EF[Entity Framework Core<br/>ORM]
    end

    DB[(SQLite Database<br/>synergyspace.db)]

    User -->|HTTP Requests| Controllers
    Controllers -->|Returns| Views
    Views -->|Renders HTML| User
    Controllers -->|Uses| Identity
    Identity -->|Manages Users| EF
    Controllers -->|CRUD Operations| EF
    EF -->|Reads/Writes| DB

    style User fill:#e1f5ff
    style DB fill:#ffe1e1
    style Controllers fill:#fff4e1
    style Identity fill:#e1ffe1
```

## Option 2: Detailed Layer Diagram

```mermaid
graph TD
    subgraph "Presentation Layer"
        Browser[🌐 Web Browser]
        Views[📄 Razor Views<br/>Register.cshtml<br/>Login.cshtml<br/>Dashboard/Index.cshtml]
    end

    subgraph "Application Layer (MainApp)"
        Controllers[🎮 Controllers]
        Auth[AuthController<br/>Register/Login/Logout]
        Dashboard[DashboardController<br/>Index]

        Controllers --> Auth
        Controllers --> Dashboard
    end

    subgraph "Business/Service Layer"
        Identity[🔐 ASP.NET Identity<br/>UserManager<br/>SignInManager]
        Models[📦 Models<br/>User<br/>RegisterViewModel<br/>LoginViewModel]
    end

    subgraph "Data Layer"
        EF[Entity Framework Core]
        Context[AppDbContext<br/>IdentityDbContext]

        EF --> Context
    end

    DB[(💾 SQLite<br/>synergyspace.db<br/>AspNetUsers<br/>AspNetRoles<br/>etc.)]

    Browser <-->|HTTP/HTTPS| Controllers
    Controllers -->|Return Views| Views
    Views -->|Rendered to| Browser
    Controllers -->|Uses| Identity
    Controllers -->|Uses| Models
    Identity -->|Manages| Context
    Controllers -->|Access via| Context
    Context -->|SQL| DB

    style Browser fill:#e1f5ff
    style DB fill:#ffe1e1
    style Identity fill:#e1ffe1
    style Controllers fill:#fff4e1
```

## Option 3: Request Flow Diagram

```mermaid
sequenceDiagram
    actor User
    participant Browser
    participant AuthController
    participant Identity
    participant EF as Entity Framework
    participant DB as SQLite DB

    User->>Browser: Visit /Auth/Register
    Browser->>AuthController: GET /Auth/Register
    AuthController-->>Browser: Returns Register.cshtml
    Browser-->>User: Shows registration form

    User->>Browser: Fills form & submits
    Browser->>AuthController: POST /Auth/Register
    AuthController->>Identity: CreateAsync(user, password)
    Identity->>EF: Save user to database
    EF->>DB: INSERT INTO AspNetUsers
    DB-->>EF: Success
    EF-->>Identity: User created
    Identity-->>AuthController: IdentityResult.Succeeded
    AuthController->>Identity: SignInAsync(user)
    Identity-->>AuthController: User signed in
    AuthController-->>Browser: Redirect to /Dashboard
    Browser->>User: Shows Dashboard
```

## Option 4: Component Diagram

```mermaid
graph LR
    subgraph "Single ASP.NET Core Process"
        subgraph "HTTP Pipeline"
            Kestrel[Kestrel Web Server<br/>:5108]
            Middleware[Middleware<br/>Authentication<br/>Authorization<br/>Routing]
        end

        subgraph "MVC Framework"
            Router[Router]
            Controllers[Controllers]
            Views[Razor View Engine]
        end

        subgraph "Authentication"
            Identity[Identity Services]
            UserManager[UserManager]
            SignInManager[SignInManager]
        end

        subgraph "Data Access"
            DbContext[AppDbContext]
            EFCore[EF Core 9.0]
        end
    end

    SQLite[(SQLite File<br/>synergyspace.db)]

    Kestrel --> Middleware
    Middleware --> Router
    Router --> Controllers
    Controllers --> Identity
    Controllers --> Views
    Identity --> UserManager
    Identity --> SignInManager
    UserManager --> DbContext
    SignInManager --> DbContext
    Controllers --> DbContext
    DbContext --> EFCore
    EFCore --> SQLite

    style Kestrel fill:#4CAF50
    style Identity fill:#2196F3
    style SQLite fill:#FF9800
```

## Option 5: Deployment View (What's Actually Running)

```mermaid
graph TB
    subgraph "Development Machine"
        subgraph "Terminal"
            CLI[dotnet run]
        end

        subgraph "Process: MainApp.exe"
            App[ASP.NET Core App<br/>localhost:5108]
        end

        subgraph "File System"
            Code[Source Code<br/>Controllers/<br/>Views/<br/>Models/]
            DB[(synergyspace.db<br/>16KB → 104KB)]
        end

        Browser[Web Browser<br/>http://localhost:5108]
    end

    CLI -->|Launches| App
    App -->|Serves| Browser
    App -->|Reads/Writes| DB
    App -->|Loads| Code

    style CLI fill:#4CAF50
    style App fill:#2196F3
    style DB fill:#FF9800
    style Browser fill:#9C27B0
```

## Option 6: Technology Stack Diagram

```mermaid
graph TB
    subgraph "Frontend (Server-Rendered)"
        HTML[HTML5]
        CSS[Bootstrap 5]
        Razor[Razor Pages<br/>@model, @ViewData]
        JS[jQuery + Bootstrap.js]
    end

    subgraph "Backend (.NET 9.0)"
        MVC[ASP.NET Core MVC]
        Identity[ASP.NET Identity 9.0]
        EF[Entity Framework Core 9.0]
    end

    subgraph "Database"
        SQLite[SQLite<br/>Embedded DB]
    end

    subgraph "Development Tools"
        CLI[.NET CLI]
        EFCLI[EF Core Tools<br/>dotnet ef]
    end

    Razor --> HTML
    Razor --> CSS
    HTML --> JS
    MVC --> Razor
    MVC --> Identity
    MVC --> EF
    EF --> SQLite
    CLI --> MVC
    EFCLI --> EF

    style MVC fill:#512BD4
    style Identity fill:#2196F3
    style SQLite fill:#003B57
```

---

## 📝 How to Use These Diagrams

### In GitHub (Recommended):

1. Mermaid renders automatically in `.md` files
2. Copy any diagram above into your documentation
3. Push to GitHub and it will render beautifully

### As Image (For Presentations):

1. Use https://mermaid.live
2. Paste the Mermaid code
3. Export as PNG/SVG

### In VS Code:

1. Install "Markdown Preview Mermaid Support" extension
2. Preview this file (Ctrl+Shift+V)
3. See diagrams rendered live

---

## 🎯 Which Diagram to Use?

- **Option 1 (Simple)**: Best for README.md, quick overview
- **Option 2 (Detailed Layers)**: Best for technical documentation
- **Option 3 (Sequence)**: Best for explaining user flows
- **Option 4 (Components)**: Best for understanding internal structure
- **Option 5 (Deployment)**: Best for showing what's actually running
- **Option 6 (Tech Stack)**: Best for showing technologies used

**My Recommendation:** Use **Option 1** in your main README, and **Option 2** in `/docs/diagrams/`
