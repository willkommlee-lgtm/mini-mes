using Microsoft.EntityFrameworkCore;
using Mes.Domain.Entities;
using Mes.Infrastructure;

namespace Mes.Api.Features.WorkOrders;

public interface IWorkOrderQueryService
{
    Task<IReadOnlyList<WorkOrderListItemDto>> ListAsync(WorkOrderStatus? status, CancellationToken cancellationToken);

    Task<WorkOrderListItemDto?> GetByIdAsync(int id, CancellationToken cancellationToken);
}

/// <summary>
/// Read-only queries for work orders. Soft-deleted rows are excluded by the global query filter.
/// </summary>
public class WorkOrderQueryService(MesDbContext db) : IWorkOrderQueryService
{
    public async Task<IReadOnlyList<WorkOrderListItemDto>> ListAsync(
        WorkOrderStatus? status, CancellationToken cancellationToken)
    {
        var query = db.WorkOrders.AsNoTracking();

        if (status is not null)
        {
            query = query.Where(w => w.Status == status);
        }

        return await query
            .OrderBy(w => w.Priority)
            // Scheduled work orders first, unscheduled ones last (explicit, because databases sort NULL differently).
            .ThenBy(w => w.PlannedStartAt == null)
            .ThenBy(w => w.PlannedStartAt)
            .ThenBy(w => w.Id)
            .Select(ToDto)
            .ToListAsync(cancellationToken);
    }

    public Task<WorkOrderListItemDto?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        db.WorkOrders
            .AsNoTracking()
            .Where(w => w.Id == id)
            .Select(ToDto)
            .SingleOrDefaultAsync(cancellationToken);

    private static readonly System.Linq.Expressions.Expression<Func<WorkOrder, WorkOrderListItemDto>> ToDto =
        w => new WorkOrderListItemDto(
            w.Id,
            w.WorkOrderNo,
            w.ItemCode,
            w.PlannedQty,
            w.Status,
            w.Priority,
            w.EquipmentCode,
            w.PlannedStartAt,
            w.PlannedEndAt,
            w.StartedAt,
            w.CompletedAt);
}
