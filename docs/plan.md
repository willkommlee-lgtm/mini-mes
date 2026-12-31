# Plan

Seven weeks of work, organised so that something demonstrable exists at the end
of every week. Status is tracked separately; this file holds the sequence.

## Milestones

| Week | Goal | Demonstrable at the end |
|------|------|------------------------|
| 0 | Environment, solution skeleton | API starts, Swagger opens |
| 1 | One vertical slice, then master data | Data visible in the browser; repository published |
| 2 | Recipe + work order + auth | Login works, approved recipes gate release |
| 3 | Inventory | Receiving, stock on hand, adjustments, aging |
| 4 | Production + equipment | Live measurements streaming to the UI |
| 5 | Inspection, traceability, dashboard | All nine modules present, tracing works |
| 6 | Docker, CI, deployment, docs | One URL opens the running system |
| 7 (optional) | Kubernetes manifests | Manifests running on a local cluster |

## Tasks

### Week 0 — environment
- .NET SDK, VS Code with C# Dev Kit, PostgreSQL container, DBeaver
- Solution: Api, Domain, Infrastructure, Tests
- React + Vite project
- Read the Web API and EF Core tutorials

### Week 1 — vertical slice, then master data
- `WorkOrder` entity and table
- `DbContext` and first migration
- `GET /api/workorders`
- One React page calling it; CORS; Ant Design table; TanStack Query
- Master data entities, BOM structure, CRUD endpoints and screens
- Publish the repository with a README draft

### Week 2 — recipe, work order, authentication
- `Recipe` / `RecipeVersion`, approval, approved-version lookup — concept 1
- Work order creation, release, state transitions — concept 2
- Optimistic concurrency and transactions
- `AuditLog` applied to every write
- Identity + JWT, operator and supervisor roles, login screen

### Week 3 — inventory
- `Lot` and stock tables
- Receiving; stock on hand by item and by lot
- Adjustments and scrapping with reason codes — concept 4
- Aging rules and expired-lot queries — concept 3

### Week 4 — production and equipment
- `MaterialIssueDraft` / `MaterialIssue` — concept 6
- Production records per batch or bag
- Per-stage consumption rules — concept 5
- Draft-to-confirmed transfer; duplicate prevention
- Equipment simulator; measurement endpoint; SignalR hub and live screen
- Utilisation calculation

### Week 5 — inspection, traceability, dashboard
- `InspectionSpec` with limits; results and pass/fail — concept 7
- Downstream release gate
- `LotGenealogy`; forward and backward tracing queries and screen
- Dashboard aggregation and charts

### Week 6 — infrastructure and finish
- Multi-stage Dockerfile for the API; full docker-compose
- GitHub Actions: build and test
- Deployment; environment variables and secrets
- Domain logic test coverage
- README: architecture, screenshots, design decisions

### Week 7 — optional
- Deployment, Service and ConfigMap manifests
- Run on a local cluster (kind or minikube)
- Document why the database stays outside the cluster

## Working rules

- Write the plan for a task, review it, then implement.
- One module at a time.
- Business logic goes in Domain and is tested without a database.
- Commit per task: `feat(workorder): add list API [#11]`
