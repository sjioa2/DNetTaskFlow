# TaskFlow — Microsoft .NET 10 Application Standard

- **Solution:** `TaskFlow.sln`
- **Target Framework:** `.NET 10 (LTS)`
- **Architecture:** Clean Architecture (Microsoft Enterprise Standard)
- **Database:** SQL Server (`task_flow_db` / `task_flow` schema) + EF Core migrations

---

## Repository Layout

```text
taskflow-api/
├── .editorconfig
├── .gitignore
├── Directory.Build.props                       # Shared build settings (net10.0, nullable, warnings as errors)
├── Directory.Packages.props                    # Central Package Management (CPM)
├── global.json                                 # Pinned .NET 10 SDK version
├── README.md
├── FOLDER-STRUCTURE.md                         # This file
├── TaskFlow.sln
│
├── database/
│   └── scripts/
│       └── 001_init_task_flow_db.sql           # One-time DB, login, user & schema bootstrap (DBeaver-ready)
│
├── src/
│   ├── TaskFlow.Api/                           # HTTP Entry Point (Minimal APIs, Middleware, DI root)
│   │   ├── Endpoints/
│   │   │   └── UserEndpoints.cs
│   │   ├── Extensions/
│   │   │   └── EndpointExtensions.cs
│   │   ├── Middleware/
│   │   │   └── GlobalExceptionHandler.cs       # RFC 7807 ProblemDetails
│   │   ├── appsettings.json
│   │   ├── appsettings.Development.json
│   │   ├── Program.cs                         # Applies pending EF Core migrations in Development
│   │   └── TaskFlow.Api.csproj
│   │
│   ├── TaskFlow.Application/                   # Business Logic & Use Cases (Feature-Sliced)
│   │   ├── Common/
│   │   │   ├── Interfaces/
│   │   │   │   ├── IAppDbContext.cs
│   │   │   │   └── IPasswordHasher.cs
│   │   │   └── Models/
│   │   │       └── Result.cs
│   │   ├── Features/
│   │   │   └── Users/
│   │   │       ├── CreateUser/
│   │   │       │   ├── CreateUserCommand.cs
│   │   │       │   ├── CreateUserHandler.cs
│   │   │       │   └── CreateUserValidator.cs
│   │   │       ├── GetUser/
│   │   │       │   ├── GetUserQuery.cs
│   │   │       │   └── GetUserHandler.cs
│   │   │       └── DTOs/
│   │   │           └── UserResponse.cs
│   │   ├── DependencyInjection.cs              # AddApplication()
│   │   └── TaskFlow.Application.csproj
│   │
│   ├── TaskFlow.Domain/                        # Core Enterprise Models (Zero Dependencies)
│   │   ├── Entities/
│   │   │   └── User.cs
│   │   ├── ValueObjects/
│   │   │   ├── UserPreferences.cs
│   │   │   ├── NotificationSettings.cs
│   │   │   └── UserMetadata.cs
│   │   ├── Enums/
│   │   │   ├── UserRole.cs
│   │   │   └── UserStatus.cs
│   │   ├── Exceptions/
│   │   │   └── DomainException.cs
│   │   └── TaskFlow.Domain.csproj
│   │
│   └── TaskFlow.Infrastructure/                # External Concerns (SQL Server, EF Core 10, Auth)
│       ├── Persistence/
│   │       ├── Configurations/
│   │       │   └── UserConfiguration.cs        # IEntityTypeConfiguration<User>
│   │       ├── Migrations/                     # EF Core-managed schema migrations
│   │       └── AppDbContext.cs                 # Default schema: task_flow
│       ├── Services/
│       │   └── PasswordHasher.cs
│       ├── DependencyInjection.cs              # SQL Server and task_flow migration-history configuration
│       └── TaskFlow.Infrastructure.csproj
│
└── tests/
    ├── TaskFlow.UnitTests/                     # Fast, isolated Domain & Application tests
    │   ├── Domain/
    │   ├── Application/
    │   └── TaskFlow.UnitTests.csproj
    │
    └── TaskFlow.IntegrationTests/              # API & SQL Server integration tests
        ├── Fixtures/
        ├── Endpoints/
        └── TaskFlow.IntegrationTests.csproj
```

---

## Layer Dependency Rules

| Layer | Project | Allowed References | Responsibility |
| :--- | :--- | :--- | :--- |
| **Domain** | `TaskFlow.Domain` | *None* | Entities, value objects, enums, domain exceptions. Zero NuGet packages. |
| **Application** | `TaskFlow.Application` | `TaskFlow.Domain` | Use cases, CQRS handlers, validators, DTOs, interfaces (`IAppDbContext`). |
| **Infrastructure** | `TaskFlow.Infrastructure` | `TaskFlow.Application` | EF Core 10 `AppDbContext`, SQL Server mappings, password hashing, external services. |
| **Api** | `TaskFlow.Api` | `TaskFlow.Application`, `TaskFlow.Infrastructure` | Minimal APIs, OpenAPI/Scalar, exception handling, DI composition root. |

---

## Key Conventions

- **Central Package Management:** All NuGet package versions live in `Directory.Packages.props`; `.csproj` files omit `Version` attributes.
- **Database Ownership:** EF Core migrations own application DDL under `TaskFlow.Infrastructure/Persistence/Migrations`.
- **Schema Isolation:** Application tables and EF Core migration history reside in the `task_flow` schema inside `task_flow_db`.
- **Timestamps & IDs:** Store all timestamps in UTC (`DateTimeOffset` / `DATETIMEOFFSET(7)`) and generate primary keys in application code using `Guid.CreateVersion7()`.

## EF Core Migration Workflow

EF Core 10 is the only application-schema migration system used by this project.

- Run `database/scripts/001_init_task_flow_db.sql` once with a SQL Server administrator to create the database, login, and `task_flow` schema. EF Core migrations manage application tables, not server-level logins.
- Keep migration source files in `src/TaskFlow.Infrastructure/Persistence/Migrations`. EF Core package versions are centrally managed in `Directory.Packages.props`.
- Install the matching EF CLI tool once if it is not already installed, then create migrations from the repository root:

  ```powershell
  dotnet tool install --global dotnet-ef --version 10.0.16
  dotnet ef migrations add AddFeature --project src\TaskFlow.Infrastructure\TaskFlow.Infrastructure.csproj --startup-project src\TaskFlow.Api\TaskFlow.Api.csproj --output-dir Persistence\Migrations
  ```

- In the Development environment, `TaskFlow.Api/Program.cs` calls `Database.MigrateAsync()` at startup. Pending migrations and the `task_flow.__EFMigrationsHistory` table are applied automatically. A pre-generated migration can run at startup without installing `dotnet-ef`.
- The initial migration checks whether `task_flow.users` already exists before creating it, preserving a manually created table and its data. Do not drop that table to run the migration.
- Production does not run migrations automatically; apply reviewed migrations through the deployment process before deploying the application.