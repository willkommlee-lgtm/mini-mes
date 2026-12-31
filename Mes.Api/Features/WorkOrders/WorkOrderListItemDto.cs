using Mes.Domain.Entities;

namespace Mes.Api.Features.WorkOrders;

/// <summary>
/// API contract for a work order. Kept separate from the entity so the contract
/// does not change every time the entity does.
/// </summary>
public record WorkOrderListItemDto(
    int Id,
    string WorkOrderNo,
    string ItemCode,
    decimal PlannedQty,
    WorkOrderStatus Status,
    int Priority,
    string? EquipmentCode,
    DateTime? PlannedStartAt,
    DateTime? PlannedEndAt,
    DateTime? StartedAt,
    DateTime? CompletedAt);
