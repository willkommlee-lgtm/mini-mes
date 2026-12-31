import { useMutation, useQueryClient } from '@tanstack/react-query'
import { App, Button, Popconfirm, Space } from 'antd'
import {
  changeWorkOrderStatus,
  type WorkOrder,
  type WorkOrderStatus,
  type WorkOrderStep,
} from '../api/workOrders'

// The next step for each status. The server checks the same rule again.
const NEXT_STEP: Partial<Record<WorkOrderStatus, { step: WorkOrderStep; label: string }>> = {
  Draft: { step: 'release', label: 'Release' },
  Released: { step: 'start', label: 'Start' },
  InProgress: { step: 'complete', label: 'Complete' },
}

export function WorkOrderActions({ order }: { order: WorkOrder }) {
  const { message } = App.useApp()
  const queryClient = useQueryClient()

  const change = useMutation({
    mutationFn: (step: WorkOrderStep) => changeWorkOrderStatus(order.id, step),
    onError: (error) => {
      // Not returned: otherwise the button would wait until the message disappears.
      void message.error(error.message)
    },
    // Also after an error: someone else may have changed the order in the meantime.
    onSettled: () => queryClient.invalidateQueries({ queryKey: ['workOrders'] }),
  })

  const next = NEXT_STEP[order.status]
  const canCancel = order.status === 'Draft' || order.status === 'Released'

  return (
    <Space>
      {next && (
        <Button size="small" type="primary" loading={change.isPending} onClick={() => change.mutate(next.step)}>
          {next.label}
        </Button>
      )}
      {canCancel && (
        <Popconfirm
          title={`Cancel ${order.workOrderNo}?`}
          okText="Cancel order"
          cancelText="Keep"
          onConfirm={() => change.mutate('cancel')}
        >
          <Button size="small" disabled={change.isPending}>Cancel</Button>
        </Popconfirm>
      )}
    </Space>
  )
}
