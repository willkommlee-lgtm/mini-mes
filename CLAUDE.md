# MiniMES

A Manufacturing Execution System for a rubber compounding plant, built as a
portfolio project. Web-based: React front end, ASP.NET Core REST API, SQL Server.

## Domain

Rubber compounding, four process stages:

1. **Powder Weighing** — raw materials are weighed and bagged
2. **Primary Mixing** — powder and rubber are mixed into an intermediate compound
3. **Final Mixing** — the intermediate compound becomes the final compound
4. **Property Inspection** — the final compound is tested before downstream release

**Scope boundary:** this system is the MES layer only. Shop-floor terminals (DAS),
PLC interlocks and equipment signal handling are out of scope. An equipment
simulator stands in for them and calls the MES over REST.

## Stack

- .NET 10 (LTS), ASP.NET Core Web API with controllers
- EF Core, code-first migrations
- SQL Server 2022 in a Docker container
- SignalR for live equipment data
- React + TypeScript + Vite, Ant Design, TanStack Query
- ASP.NET Core Identity + JWT
- FluentValidation, Serilog, xUnit

Do not add libraries beyond this list without asking.

## Project layout

```
MiniMes.Api/             Controllers grouped per module under Features/
MiniMes.Domain/          Entities and domain rules. References nothing.
MiniMes.Infrastructure/  DbContext, migrations. References Domain.
MiniMes.Tests/           Domain logic tests.
web/                     React front end.
```

Dependency direction is one-way: **Api -> Infrastructure -> Domain**.
Domain must never reference EF Core, ASP.NET Core, or another project. Domain
logic has to be testable without a database.

## Conventions

- All code, comments, commit messages and documentation in **English**.
- Entities: PascalCase, singular — `WorkOrder`, `MaterialIssue`, `LotGenealogy`.
- A module's controller, service and DTOs live together in
  `MiniMes.Api/Features/<Module>/` (vertical slice).
- A state change that carries business rules gets its own action endpoint
  (`POST /api/workorders/{id}/release`), not a generic `PUT`.
- Every write operation is recorded in `AuditLog`.
- Records are never physically deleted — use the `IsDeleted` flag.
- Connection strings and secrets come from environment variables or user secrets,
  never from a committed `appsettings.json`.

## Working rules

- Plan before implementing. Write the plan, wait for review, then code.
- One module at a time.
- Business logic belongs in Domain, not in controllers.
- Commit per task, with the plan's task number: `feat(workorder): add list API [#11]`

## Commands

```
docker compose up -d                                 start the database
dotnet build                                         build the solution
dotnet watch --project MiniMes.Api                   run the API with hot reload
dotnet test                                          run tests

dotnet ef migrations add <Name> --project MiniMes.Infrastructure --startup-project MiniMes.Api
dotnet ef database update --project MiniMes.Infrastructure --startup-project MiniMes.Api
```

## Important

This project is modelled on production MES experience, but it contains **no
identifiers, table names, procedure names or system names from any employer**.
Keep it that way — describe structures in generic manufacturing terms only.
