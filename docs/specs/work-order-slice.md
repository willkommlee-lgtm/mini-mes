# Spec: Work Order — vertical slice

The first slice through the whole stack: entity -> database -> API -> screen.
Everything built after this copies the pattern established here, so the shape
matters more than the feature.

Covers plan tasks: WorkOrder entity, DbContext and first migration, list
endpoint, Swagger check.

## Entity

`MiniMes.Domain/Entities/WorkOrder.cs`

| Field | Type | Notes |
|-------|------|-------|
| `Id` | `int` | Primary key, identity |
| `WorkOrderNo` | `string` | Business key, unique, max 30. Example `WO-2026-0001` |
| `ItemCode` | `string` | Produced item, max 30 |
| `PlannedQty` | `decimal` | Precision (18,3) |
| `Status` | `WorkOrderStatus` | Enum, see below |
| `Priority` | `int` | Lower runs first. Default 100 |
| `EquipmentCode` | `string?` | Assigned equipment, max 30, nullable |
| `PlannedStartAt` | `DateTime?` | |
| `PlannedEndAt` | `DateTime?` | |
| `RowVersion` | `byte[]` | Concurrency token |

`WorkOrderStatus`: `Draft`, `Released`, `InProgress`, `Completed`, `Cancelled`.

### Base class

`MiniMes.Domain/Common/AuditableEntity.cs` — every entity inherits from it.

| Field | Type |
|-------|------|
| `CreatedAt` | `DateTime` |
| `CreatedBy` | `string` |
| `UpdatedAt` | `DateTime?` |
| `UpdatedBy` | `string?` |
| `IsDeleted` | `bool` |

## Design decisions

**Surrogate key separate from business key.** `Id` is an int identity; the
number people use on the floor is `WorkOrderNo`. If the numbering scheme ever
changes, foreign keys do not break, and joins stay on a narrow integer.

**Status is stored as a string, not an int.** Reading the table directly is a
daily activity when diagnosing a manufacturing system; `Released` is useful in a
query result, `1` is not. Configure with `.HasConversion<string>()`.

**`RowVersion` exists from the first migration.** Optimistic concurrency is
week 2 work, but adding the column later means another migration and backfilling
existing rows. The column costs nothing while unused.

**`ItemCode` and `EquipmentCode` are strings, not foreign keys — for now.**
Master data tables do not exist yet. They become foreign keys in a later
migration once the Master Data module lands. This is deliberate sequencing, not
an oversight.

## EF configuration

`MiniMes.Infrastructure/MesDbContext.cs`

- Unique index on `WorkOrderNo`
- `PlannedQty` precision `(18,3)`
- `Status` converted to string
- `RowVersion` marked `IsRowVersion()`
- Global query filter excluding `IsDeleted == true`
- Connection string read from configuration, never hard-coded

Use a separate `IEntityTypeConfiguration<WorkOrder>` class rather than putting
everything in `OnModelCreating` — the context has to stay readable once there
are twenty entities.

## Migration

Name it `InitialCreate`.

```
dotnet ef migrations add InitialCreate --project MiniMes.Infrastructure --startup-project MiniMes.Api
dotnet ef database update --project MiniMes.Infrastructure --startup-project MiniMes.Api
```

## Seed data

Five work orders so the screen has something to show: a mix of statuses, two
item codes, varied priorities and planned dates.

## API

`MiniMes.Api/Features/WorkOrders/`

| Endpoint | Behaviour |
|----------|-----------|
| `GET /api/workorders` | List. Optional `?status=` filter. Ordered by `Priority`, then `PlannedStartAt` |
| `GET /api/workorders/{id}` | Single, 404 when absent |

Return a `WorkOrderListItemDto`, not the entity — the API contract should not
move every time the entity does.

## Out of scope for this slice

Creation and state transitions (week 2), foreign keys to master data,
authentication, and automatic audit-field population. The audit fields exist but
are set manually in seed data for now.

## Done when

1. `dotnet ef database update` creates the table; it is visible in SSMS
2. Swagger lists both endpoints and `GET /api/workorders` returns the seeded rows
3. `dotnet build` is clean, with no EF precision or nullability warnings
