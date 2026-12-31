export type WorkOrderStatus = 'Draft' | 'Released' | 'InProgress' | 'Completed' | 'Cancelled'

// Same shape as WorkOrderListItemDto on the server.
export type WorkOrder = {
  id: number
  workOrderNo: string
  itemCode: string
  plannedQty: number
  status: WorkOrderStatus
  priority: number
  equipmentCode: string | null
  plannedStartAt: string | null
  plannedEndAt: string | null
}

// GET /api/workorders
export async function getWorkOrders(): Promise<WorkOrder[]> {
  const response = await fetch('/api/workorders')
  if (!response.ok) throw new Error(`The server answered with status ${response.status}.`)
  return response.json()
}
