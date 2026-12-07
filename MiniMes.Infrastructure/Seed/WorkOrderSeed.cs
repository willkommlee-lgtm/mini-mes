using MiniMes.Domain.Entities;

namespace MiniMes.Infrastructure.Seed;

/// <summary>
/// Sample work orders so the list screen has data. Values are fixed literals:
/// anything computed (such as DateTime.UtcNow) would change every migration.
/// </summary>
internal static class WorkOrderSeed
{
    private const string SeedUser = "seed";
    private static readonly DateTime SeededAt = new(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc);

    public static readonly object[] Data =
    [
        Create(1, "WO-2026-0001", "CMP-A100", 1200.000m, WorkOrderStatus.Completed, 10, "MX-01",
            new(2026, 12, 2, 6, 0, 0, DateTimeKind.Utc), new(2026, 12, 2, 14, 0, 0, DateTimeKind.Utc)),
        Create(2, "WO-2026-0002", "CMP-A100", 800.500m, WorkOrderStatus.InProgress, 50, "MX-02",
            new(2026, 12, 7, 6, 0, 0, DateTimeKind.Utc), new(2026, 12, 7, 14, 0, 0, DateTimeKind.Utc)),
        Create(3, "WO-2026-0003", "CMP-B200", 1500.000m, WorkOrderStatus.Released, 100, "MX-01",
            new(2026, 12, 8, 6, 0, 0, DateTimeKind.Utc), new(2026, 12, 8, 18, 0, 0, DateTimeKind.Utc)),
        Create(4, "WO-2026-0004", "CMP-B200", 650.250m, WorkOrderStatus.Released, 100, "MX-02",
            new(2026, 12, 9, 6, 0, 0, DateTimeKind.Utc), new(2026, 12, 9, 12, 0, 0, DateTimeKind.Utc)),
        // Unscheduled draft: no equipment and no planned dates yet.
        Create(5, "WO-2026-0005", "CMP-A100", 1000.000m, WorkOrderStatus.Draft, 200, null, null, null),
        // Unscheduled, tied on priority with WO-2026-0003 and -0004: exercises the
        // "scheduled first, unscheduled last" ordering within one priority.
        Create(6, "WO-2026-0006", "CMP-B200", 900.000m, WorkOrderStatus.Draft, 100, null, null, null),
    ];

    // Anonymous objects rather than WorkOrder instances, so the database-generated
    // RowVersion is left out of the seed instead of being sent as a value.
    private static object Create(
        int id, string workOrderNo, string itemCode, decimal plannedQty, WorkOrderStatus status,
        int priority, string? equipmentCode, DateTime? plannedStartAt, DateTime? plannedEndAt) =>
        new
        {
            Id = id,
            WorkOrderNo = workOrderNo,
            ItemCode = itemCode,
            PlannedQty = plannedQty,
            Status = status,
            Priority = priority,
            EquipmentCode = equipmentCode,
            PlannedStartAt = plannedStartAt,
            PlannedEndAt = plannedEndAt,
            CreatedAt = SeededAt,
            CreatedBy = SeedUser,
            IsDeleted = false,
        };
}
