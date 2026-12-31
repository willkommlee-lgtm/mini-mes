using Mes.Domain.Entities;

namespace Mes.Tests.Domain;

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

    private static readonly DateTime Now = new(2027, 1, 4, 6, 0, 0, DateTimeKind.Utc);

    private static WorkOrder NewWorkOrder() => new() { WorkOrderNo = "WO-2027-0001", ItemCode = "CMP-A100" };

    [Fact]
    public void Runs_through_release_start_and_complete_and_records_the_times()
    {
        var workOrder = NewWorkOrder();

        Assert.True(workOrder.TryRelease());
        Assert.True(workOrder.TryStart(Now));
        Assert.True(workOrder.TryComplete(Now.AddHours(8)));

        Assert.Equal(WorkOrderStatus.Completed, workOrder.Status);
        Assert.Equal(Now, workOrder.StartedAt);
        Assert.Equal(Now.AddHours(8), workOrder.CompletedAt);
    }

    [Fact]
    public void Cannot_start_before_release()
    {
        var workOrder = NewWorkOrder();

        Assert.False(workOrder.TryStart(Now));

        Assert.Equal(WorkOrderStatus.Draft, workOrder.Status);
        Assert.Null(workOrder.StartedAt);
    }

    [Fact]
    public void Cannot_cancel_after_start()
    {
        var workOrder = NewWorkOrder();
        workOrder.TryRelease();
        workOrder.TryStart(Now);

        Assert.False(workOrder.TryCancel());

        Assert.Equal(WorkOrderStatus.InProgress, workOrder.Status);
    }
}
