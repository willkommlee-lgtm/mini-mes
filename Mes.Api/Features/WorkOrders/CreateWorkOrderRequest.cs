using System.ComponentModel.DataAnnotations;
using Mes.Domain.Entities;

namespace Mes.Api.Features.WorkOrders;

/// <summary>
/// What a user enters to create a work order. The number, status and audit fields are set by the server.
/// </summary>
public class CreateWorkOrderRequest : IValidatableObject
{
    [Required, StringLength(30)]
    public string ItemCode { get; init; } = string.Empty;

    [Range(0.001, 999_999_999)]
    public decimal PlannedQty { get; init; }

    /// <summary>Lower runs first.</summary>
    [Range(1, 999)]
    public int Priority { get; init; } = WorkOrder.DefaultPriority;

    [StringLength(30)]
    public string? EquipmentCode { get; init; }

    public DateTimeOffset? PlannedStartAt { get; init; }

    public DateTimeOffset? PlannedEndAt { get; init; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (PlannedEndAt <= PlannedStartAt)
        {
            yield return new ValidationResult(
                "The planned end must be after the planned start.", [nameof(PlannedEndAt)]);
        }
    }
}
