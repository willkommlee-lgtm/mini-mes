import { BrowserRouter, Navigate, Route, Routes } from 'react-router-dom'
import { AppLayout } from './AppLayout'
import { DashboardPage } from './pages/DashboardPage'
import { WorkOrdersPage } from './pages/WorkOrdersPage'

// Add a page here and it gets both a menu entry and an address.
const pages = [
  { path: '/dashboard', title: 'Dashboard', element: <DashboardPage /> },
  { path: '/work-orders', title: 'Work Orders', element: <WorkOrdersPage /> },
]

export default function App() {
  return (
    <BrowserRouter>
      <Routes>
        <Route element={<AppLayout menu={pages} />}>
          {pages.map((page) => (
            <Route key={page.path} path={page.path} element={page.element} />
          ))}
          {/* Any other address opens the work orders. */}
          <Route path="*" element={<Navigate to="/work-orders" replace />} />
        </Route>
      </Routes>
    </BrowserRouter>
  )
}
