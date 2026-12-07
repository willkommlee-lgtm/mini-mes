# MiniMES

A Manufacturing Execution System for a rubber compounding plant.

**Status: in progress.** Environment and solution structure are in place; module
work starts with work orders and master data.

## What it is

MES software tracks what a factory is actually producing: which work order is
running, which materials went into which lot, whether a batch passed inspection,
and what each machine is doing. This project implements that for a rubber
compounding line with four stages — powder weighing, primary mixing, final
mixing and property inspection.

It is built as a portfolio project, but it is designed the way a production
system is designed: audit trails on every write, no physical deletes, quality
gates enforced in the data flow rather than in reports.

## Architecture

```
React + TypeScript  ->  ASP.NET Core Web API  ->  SQL Server
                              ^
                     Equipment simulator
```

- **.NET 10**, ASP.NET Core Web API, EF Core code-first
- **SQL Server 2022** in a container
- **React + TypeScript**, Ant Design, TanStack Query
- **SignalR** for live equipment measurements
- An **equipment simulator** stands in for shop-floor hardware

The system is the MES layer only. Shop-floor terminals and PLC interlocks are
out of scope by design; the simulator calls the API the way equipment would.

## Running it

```bash
docker compose up -d                        # database
dotnet watch --project MiniMes.Api          # API
cd web && npm run dev                       # front end
```

Create a `.env` file with `DB_PASSWORD=...` before starting the database.

The API reads its connection string from configuration under the name `MesDb`,
never from a committed file. For local development, use user secrets:

```bash
dotnet user-secrets set ConnectionStrings:MesDb "Server=localhost,1433;Database=MiniMes;User Id=sa;Password=<DB_PASSWORD>;TrustServerCertificate=True" --project MiniMes.Api
```

In other environments, set the `ConnectionStrings__MesDb` environment variable.

Create the schema and seed data (`dotnet-ef` is pinned as a local tool):

```bash
dotnet tool restore
dotnet ef database update --project MiniMes.Infrastructure --startup-project MiniMes.Api
```

## Documentation

- [Design](docs/design.md) — architecture, modules, entities, API surface
- [Core concepts](docs/concepts.md) — the seven design decisions worth reading
- [Plan](docs/plan.md) — build sequence

## Note

This project is modelled on production MES experience. It contains no
identifiers, schema names or system names from any employer.
