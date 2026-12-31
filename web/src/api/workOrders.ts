import { post, request } from './client'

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
  startedAt: string | null
  completedAt: string | null
}

// Each step has its own address on the server, e.g. POST /api/workorders/7/start
export type WorkOrderStep = 'release' | 'start' | 'complete' | 'cancel'

export type NewWorkOrder = {
  itemCode: string
  plannedQty: number
  priority: number
  equipmentCode?: string
  plannedStartAt?: string
  plannedEndAt?: string
}

const URL = '/api/workorders'

export const getWorkOrders = () => request<WorkOrder[]>(URL)

export const createWorkOrder = (order: NewWorkOrder) => post<WorkOrder>(URL, order)

export const changeWorkOrderStatus = (id: number, step: WorkOrderStep) =>
  post<WorkOrder>(`${URL}/${id}/${step}`)
