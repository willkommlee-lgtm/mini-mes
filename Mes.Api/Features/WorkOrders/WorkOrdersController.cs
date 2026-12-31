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
}
