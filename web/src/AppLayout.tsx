import { Layout, Menu } from 'antd'
import { Link, Outlet, useLocation } from 'react-router-dom'

type Props = {
  menu: { path: string; title: string }[]
}

// The frame around every page: menu on the left, current page on the right.
export function AppLayout({ menu }: Props) {
  const { pathname } = useLocation()

  return (
    <Layout style={{ minHeight: '100vh' }}>
      <Layout.Sider breakpoint="md" collapsedWidth={0}>
        <div className="app-name">MES</div>
        <Menu
          theme="dark"
          selectedKeys={[pathname]}
          items={menu.map((item) => ({
            key: item.path,
            label: <Link to={item.path}>{item.title}</Link>,
          }))}
        />
      </Layout.Sider>
      <Layout.Content className="page">
        {/* The router puts the current page here. */}
        <Outlet />
      </Layout.Content>
    </Layout>
  )
}
