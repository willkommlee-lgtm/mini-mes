using Mes.Domain.Entities;
using Mes.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Mes.Api.Features.WorkOrders;

public interface IWorkOrderCommandService
{
    /// <summary>Creates a draft work order and returns its id.</summary>
    Task<int> CreateAsync(CreateWorkOrderRequest request, CancellationToken cancellationToken);
}

/// <summary>
/// Operations that change work orders.
/// </summary>
public class WorkOrderCommandService(MesDbContext db) : IWorkOrderCommandService
{
    // Replaced by the signed-in user once login exists.
    private const string CurrentUser = "system";

    public async Task<int> CreateAsync(CreateWorkOrderRequest request, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;

        var workOrder = new WorkOrder
        {
            WorkOrderNo = await NextWorkOrderNoAsync(now.Year, cancellationToken),
            ItemCode = request.ItemCode.Trim(),
            PlannedQty = request.PlannedQty,
            Priority = request.Priority,
            EquipmentCode = string.IsNullOrWhiteSpace(request.EquipmentCode) ? null : request.EquipmentCode.Trim(),
            PlannedStartAt = request.PlannedStartAt?.UtcDateTime,
            PlannedEndAt = request.PlannedEndAt?.UtcDateTime,
            CreatedAt = now,
            CreatedBy = CurrentUser,
        };

        db.WorkOrders.Add(workOrder);
        await db.SaveChangesAsync(cancellationToken);

        return workOrder.Id;
    }

    /// <summary>
    /// Next number of the year, e.g. WO-2026-0007. If two users create an order at the same
    /// moment, the unique index rejects the second one instead of storing a duplicate number.
    /// </summary>
    private async Task<string> NextWorkOrderNoAsync(int year, CancellationToken cancellationToken)
    {
        var prefix = $"WO-{year}-";

        // Deleted orders count too, so a number is never used twice.
        var lastNo = await db.WorkOrders
            .IgnoreQueryFilters()
            .Where(w => w.WorkOrderNo.StartsWith(prefix))
            .MaxAsync(w => (string?)w.WorkOrderNo, cancellationToken);

        var next = lastNo is null ? 1 : int.Parse(lastNo[prefix.Length..]) + 1;
        return $"{prefix}{next:0000}";
    }
}
