import { useMutation, useQueryClient } from '@tanstack/react-query'
import { Alert, Button, DatePicker, Flex, Form, Input, InputNumber, Modal } from 'antd'
import { createWorkOrder } from '../api/workOrders'

type DateValue = { toISOString(): string }

type FormValues = {
  itemCode: string
  plannedQty: number
  priority: number
  equipmentCode?: string
  planned?: [DateValue, DateValue] | null
}

type Props = {
  open: boolean
  onClose: () => void
}

export function CreateWorkOrderModal({ open, onClose }: Props) {
  const [form] = Form.useForm<FormValues>()
  const queryClient = useQueryClient()

  const create = useMutation({
    mutationFn: ({ planned, ...values }: FormValues) =>
      createWorkOrder({
        ...values,
        // toISOString converts the local time to UTC, which is what the server stores.
        plannedStartAt: planned?.[0].toISOString(),
        plannedEndAt: planned?.[1].toISOString(),
      }),
    onSuccess: () => {
      // Load the list again so the new order appears.
      void queryClient.invalidateQueries({ queryKey: ['workOrders'] })
      close()
    },
  })

  function close() {
    form.resetFields()
    create.reset()
    onClose()
  }

  return (
    <Modal
      title="New work order"
      open={open}
      okText="Create"
      confirmLoading={create.isPending}
      onOk={form.submit}
      onCancel={close}
    >
      {create.error && <Alert type="error" showIcon title={create.error.message} />}
      <Form
        form={form}
        layout="vertical"
        initialValues={{ priority: 100 }}
        onFinish={(values) => create.mutate(values)}
      >
        <Form.Item name="itemCode" label="Item" rules={[{ required: true, whitespace: true, message: 'Enter an item.' }]}>
          <Input maxLength={30} />
        </Form.Item>
        <Form.Item name="plannedQty" label="Planned qty" rules={[{ required: true, message: 'Enter a quantity.' }]}>
          <InputNumber min={0.001} max={999999999} precision={3} style={{ width: '100%' }} />
        </Form.Item>
        <Form.Item
          name="priority"
          label="Priority (lower runs first)"
          rules={[{ required: true, message: 'Enter a priority.' }]}
        >
          <InputNumber min={1} max={999} precision={0} style={{ width: '100%' }} />
        </Form.Item>
        <Form.Item name="equipmentCode" label="Equipment">
          <Input maxLength={30} />
        </Form.Item>
        <Form.Item label="Planned start and end">
          <Flex gap="small">
            <Form.Item name="planned" noStyle>
              <DatePicker.RangePicker
                showTime={{ format: 'HH:mm' }}
                format="YYYY-MM-DD HH:mm"
                style={{ flex: 1 }}
              />
            </Form.Item>
            <Button onClick={() => form.setFieldValue('planned', null)}>Clear</Button>
          </Flex>
        </Form.Item>
      </Form>
    </Modal>
  )
}
