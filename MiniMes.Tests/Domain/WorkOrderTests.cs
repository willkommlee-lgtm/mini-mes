using MiniMes.Domain.Entities;

namespace MiniMes.Tests.Domain;

public class WorkOrderTests
{
    [Fact]
    public void New_work_order_defaults_to_Draft_and_priority_100()
    {
        var workOrder = new WorkOrder { WorkOrderNo = "WO-2026-0001", ItemCode = "CMP-A100" };

        Assert.Equal(WorkOrderStatus.Draft, workOrder.Status);
        Assert.Equal(100, workOrder.Priority);
        Assert.False(workOrder.IsDeleted);
    }
}
