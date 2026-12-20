# TaskFlow — Microsoft .NET 10 Folder Structure

TaskFlow uses a Clean Architecture layout with the API as the composition root.

- `src/TaskFlow.Domain`: entities, value objects, enums, and domain exceptions
- `src/TaskFlow.Application`: use cases, validators, DTOs, and application contracts
- `src/TaskFlow.Infrastructure`: EF Core, SQL Server mappings, migrations, and external services
- `src/TaskFlow.Api`: minimal API endpoints, middleware, and dependency injection
- `database/scripts`: one-time SQL Server database and login provisioning
- `tests`: unit and integration test projects

EF Core migrations own application schema changes. The API applies pending
migrations automatically at Development startup.
