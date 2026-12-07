# Design

## Architecture

```
[ React + TypeScript ]        browser, Ant Design, TanStack Query
          |  REST (queries, commands) + SignalR (live equipment data)
          v
[ ASP.NET Core Web API ]  <-- [ Equipment simulator ]  console app, stands in
          |  EF Core                                    for shop-floor equipment
          v
[ SQL Server ]                Docker container
```

The simulator is a separate process that posts measurements and production
signals to the API, the way shop-floor equipment would. It exists so the system
can be demonstrated without physical equipment.

## Process model

Rubber compounding, four stages. Lots are produced at each stage and consumed by
the next, which is what makes genealogy tracking meaningful.

```
Raw material --> Powder Weighing --> Primary Mixing --> Final Mixing --> Property Inspection --> release
                     (bag lot)      (intermediate lot)   (final lot)        (pass / fail)
```

A final-stage lot may only move downstream after it passes inspection.

## Modules

| # | Module | Depth | Responsibility |
|---|--------|-------|----------------|
| 1 | Master Data | light | Items, materials, equipment, bins, BOM lines, bin-material mapping |
| 2 | Recipe | deep | Recipe versions, approval, release of the approved version |
| 3 | Work Order | deep | Creation, release, priority, state transitions |
| 4 | Inventory | medium | Receiving, stock on hand, adjustments, scrapping, aging rules |
| 5 | Production | deep | Production records, material consumption, draft-to-confirmed transfer |
| 6 | Inspection | medium | Specs with limits, results, pass/fail gate |
| 7 | Traceability | medium | Lot genealogy, forward and backward tracing |
| 8 | Equipment | medium | Equipment status, measurement history, utilisation |
| 9 | Dashboard | light | Production summary and KPIs |

"Deep" means the module carries real business rules, concurrency handling and
audit logging, not just CRUD.

## Entities

| Area | Entities |
|------|----------|
| Master data | `Item`, `Material`, `Equipment`, `Bin`, `BomLine`, `BinMaterialMap` |
| Recipe | `Recipe`, `RecipeVersion` |
| Work order | `WorkOrder`, `WorkOrderBomLine`, `WorkOrderStatusHistory` |
| Inventory | `Lot`, `LotHistory`, `InventoryAdjustment` |
| Production | `ProductionRecord`, `MaterialIssueDraft`, `MaterialIssue` |
| Inspection | `InspectionSpec`, `InspectionResult` |
| Traceability | `LotGenealogy` |
| Equipment | `EquipmentMeasurement`, `EquipmentStatusLog` |
| Common | `AuditLog`, `AppUser`, `Role` |

## Database rules

1. Master data and transactional data are kept as separate table groups.
2. Every write operation is recorded in `AuditLog` — who, when, what.
3. No physical deletes. `IsDeleted` marks a record as removed.
4. `LotGenealogy` is a many-to-many link between a produced lot and the lots
   consumed to make it. Tracing is a recursive walk over this table.
5. Secrets live in environment variables or user secrets, never in git.

## API surface

| Module | Endpoints |
|--------|-----------|
| Master data | `GET/POST /api/items`, `/api/materials`, `/api/equipments`, `/api/bins`<br>`GET /api/items/{id}/bom` |
| Recipe | `GET /api/recipes`<br>`GET /api/recipes/approved?itemCode=`<br>`POST /api/recipes/{id}/versions`<br>`POST /api/recipe-versions/{id}/approve` |
| Work order | `GET /api/workorders`<br>`POST /api/workorders`<br>`POST /api/workorders/{id}/release`<br>`POST /api/workorders/{id}/complete` |
| Inventory | `GET /api/lots`<br>`POST /api/lots/receive`<br>`POST /api/inventory-adjustments`<br>`GET /api/lots/expired` |
| Production | `GET /api/productions?workOrderId=`<br>`POST /api/productions`<br>`POST /api/productions/{id}/confirm` |
| Inspection | `GET/POST /api/inspections`<br>`GET /api/lots/{id}/release-status` |
| Traceability | `GET /api/traceability/lots/{id}/forward`<br>`GET /api/traceability/lots/{id}/backward` |
| Equipment | `GET /api/equipments/{id}/status`<br>`POST /api/equipments/{id}/measurements` (simulator)<br>`GET /api/equipments/{id}/utilisation` |
| Dashboard | `GET /api/dashboard/summary` |
