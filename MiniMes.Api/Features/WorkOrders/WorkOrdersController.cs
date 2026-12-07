using Microsoft.AspNetCore.Mvc;
using MiniMes.Domain.Entities;

namespace MiniMes.Api.Features.WorkOrders;

[ApiController]
[Route("api/workorders")]
public class WorkOrdersController(IWorkOrderQueryService queries) : ControllerBase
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
}
