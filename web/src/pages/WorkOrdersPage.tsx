import { useQuery } from '@tanstack/react-query'
import { Alert, Button, Flex, Table, Tag, Typography, type TableProps } from 'antd'
import { useState } from 'react'
import { getWorkOrders, type WorkOrder, type WorkOrderStatus } from '../api/workOrders'
import { CreateWorkOrderModal } from './CreateWorkOrderModal'
import { WorkOrderActions } from './WorkOrderActions'

const STATUS_VIEW: Record<WorkOrderStatus, { label: string; color: string }> = {
  Draft: { label: 'Draft', color: 'default' },
  Released: { label: 'Released', color: 'blue' },
  InProgress: { label: 'In progress', color: 'orange' },
  Completed: { label: 'Completed', color: 'green' },
  Cancelled: { label: 'Cancelled', color: 'red' },
}

// The server sends UTC. Show the user's local time as 2026-12-08 07:00 (the Swedish format).
function formatDateTime(value: string | null) {
  return value ? new Date(value).toLocaleString('sv-SE', { dateStyle: 'short', timeStyle: 'short' }) : '-'
}

const columns: TableProps<WorkOrder>['columns'] = [
  { title: 'Order no.', dataIndex: 'workOrderNo' },
  { title: 'Item', dataIndex: 'itemCode' },
  {
    title: 'Planned qty',
    dataIndex: 'plannedQty',
    align: 'right',
    render: (qty: number) => qty.toLocaleString('en', { minimumFractionDigits: 3 }),
  },
  {
    title: 'Status',
    dataIndex: 'status',
    render: (status: WorkOrderStatus) => (
      <Tag color={STATUS_VIEW[status].color}>{STATUS_VIEW[status].label}</Tag>
    ),
  },
  { title: 'Priority', dataIndex: 'priority', align: 'right' },
  { title: 'Equipment', dataIndex: 'equipmentCode', render: (code: string | null) => code ?? '-' },
  { title: 'Planned start', dataIndex: 'plannedStartAt', render: formatDateTime },
  { title: 'Planned end', dataIndex: 'plannedEndAt', render: formatDateTime },
  { title: 'Started', dataIndex: 'startedAt', render: formatDateTime },
  { title: 'Completed', dataIndex: 'completedAt', render: formatDateTime },
  { title: 'Action', key: 'action', fixed: 'right', render: (_, order) => <WorkOrderActions order={order} /> },
]

export function WorkOrdersPage() {
  const [isCreating, setIsCreating] = useState(false)
  const { data, error, isFetching, refetch } = useQuery({
    queryKey: ['workOrders'],
    queryFn: getWorkOrders,
  })

  return (
    <>
      <Flex justify="space-between" align="center">
        <Typography.Title level={2}>Work Orders</Typography.Title>
        <Button type="primary" onClick={() => setIsCreating(true)}>
          New work order
        </Button>
      </Flex>
      <CreateWorkOrderModal open={isCreating} onClose={() => setIsCreating(false)} />
      {error ? (
        <Alert
          type="error"
          showIcon
          title="Could not load the work orders."
          description={error.message}
          action={<Button onClick={() => refetch()}>Retry</Button>}
        />
      ) : (
        <Table
          rowKey="id"
          columns={columns}
          dataSource={data}
          loading={isFetching}
          pagination={false}
          scroll={{ x: 'max-content' }}
        />
      )}
    </>
  )
}
