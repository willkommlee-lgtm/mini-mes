using Microsoft.AspNetCore.Mvc;
using Mes.Domain.Entities;

namespace Mes.Api.Features.WorkOrders;

[ApiController]
[Route("api/workorders")]
public class WorkOrdersController(IWorkOrderQueryService queries, IWorkOrderCommandService commands)
    : ControllerBase
{
    /// <summary>Lists work orders by priority, then planned start (unscheduled last).</summary>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<WorkOrderListItemDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<WorkOrderListItemDto>>> List(
        [FromQuery] WorkOrderStatus? status, CancellationToken cancellationToken) =>
        Ok(await queries.ListAsync(status, cancellationToken));

    /// <summary>Gets a single work order.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<WorkOrderListItemDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<WorkOrderListItemDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var workOrder = await queries.GetByIdAsync(id, cancellationToken);
        return workOrder is null ? NotFound() : Ok(workOrder);
    }

    /// <summary>Creates a work order as a draft.</summary>
    [HttpPost]
    [ProducesResponseType<WorkOrderListItemDto>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<WorkOrderListItemDto>> Create(
        CreateWorkOrderRequest request, CancellationToken cancellationToken)
    {
        var id = await commands.CreateAsync(request, cancellationToken);
        var workOrder = await queries.GetByIdAsync(id, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id }, workOrder);
    }

    /// <summary>Draft -> Released: the shop floor may start it.</summary>
    [HttpPost("{id:int}/release")]
    public Task<ActionResult<WorkOrderListItemDto>> Release(int id, CancellationToken cancellationToken) =>
        ChangeStatus(id, (w, _) => w.TryRelease(), cancellationToken);

    /// <summary>Released -> InProgress. Records the actual start time.</summary>
    [HttpPost("{id:int}/start")]
    public Task<ActionResult<WorkOrderListItemDto>> Start(int id, CancellationToken cancellationToken) =>
        ChangeStatus(id, (w, now) => w.TryStart(now), cancellationToken);

    /// <summary>InProgress -> Completed. Records the actual end time.</summary>
    [HttpPost("{id:int}/complete")]
    public Task<ActionResult<WorkOrderListItemDto>> Complete(int id, CancellationToken cancellationToken) =>
        ChangeStatus(id, (w, now) => w.TryComplete(now), cancellationToken);

    /// <summary>Draft or Released -> Cancelled.</summary>
    [HttpPost("{id:int}/cancel")]
    public Task<ActionResult<WorkOrderListItemDto>> Cancel(int id, CancellationToken cancellationToken) =>
        ChangeStatus(id, (w, _) => w.TryCancel(), cancellationToken);

    private async Task<ActionResult<WorkOrderListItemDto>> ChangeStatus(
        int id, Func<WorkOrder, DateTime, bool> step, CancellationToken cancellationToken)
    {
        var result = await commands.ChangeStatusAsync(id, step, cancellationToken);

        return result switch
        {
            StatusChangeResult.Changed => Ok(await queries.GetByIdAsync(id, cancellationToken)),
            StatusChangeResult.NotFound => NotFound(),
            _ => Problem(
                title: "The current status of this work order does not allow this step.",
                statusCode: StatusCodes.Status409Conflict),
        };
    }
}
