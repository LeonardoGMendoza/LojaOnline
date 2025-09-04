import React from 'react';
import { Layout, Menu } from 'antd';
import { 
  DashboardOutlined, 
  ShoppingOutlined, 
  UserOutlined, 
  BarChartOutlined,
  TeamOutlined,
  HistoryOutlined,
  LineChartOutlined,
  SettingOutlined
} from '@ant-design/icons';
import { useAuth } from '../../hooks/useAuth';

const { Sider } = Layout;

const Sidebar = ({ collapsed }) => {
  const { hasPermission } = useAuth();

  const menuItems = [
    {
      key: 'dashboard',
      icon: <DashboardOutlined />,
      label: 'Dashboard',
    },
    {
      key: 'sales',
      icon: <ShoppingOutlined />,
      label: 'Vendas',
    },
    {
      key: 'products',
      icon: <BarChartOutlined />,
      label: 'Produtos',
    },
    {
      key: 'customers',
      icon: <TeamOutlined />,
      label: 'Clientes',
    },
    {
      key: 'history',
      icon: <HistoryOutlined />,
      label: 'Histórico',
    },
    {
      key: 'reports',
      icon: <LineChartOutlined />,
      label: 'Relatórios',
      disabled: !hasPermission('admin')
    },
    {
      key: 'settings',
      icon: <SettingOutlined />,
      label: 'Configurações',
      disabled: !hasPermission('admin')
    },
  ];

  return (
    <Sider 
      trigger={null} 
      collapsible 
      collapsed={collapsed}
      style={{
        overflow: 'auto',
        height: '100vh',
        position: 'fixed',
        left: 0,
        top: 0,
        bottom: 0,
        boxShadow: '2px 0 8px rgba(0,21,41,.15)'
      }}
      theme="light"
    >
      <div style={{ 
        height: '64px', 
        display: 'flex', 
        alignItems: 'center', 
        justifyContent: 'center',
        borderBottom: '1px solid #f0f0f0'
      }}>
        {!collapsed ? (
          <h2 style={{ 
            color: '#1890ff', 
            margin: 0,
            fontSize: '18px'
          }}>LojaOnline</h2>
        ) : (
          <div style={{
            width: '32px',
            height: '32px',
            background: '#1890ff',
            borderRadius: '6px',
            display: 'flex',
            alignItems: 'center',
            justifyContent: 'center',
            color: 'white',
            fontWeight: 'bold'
          }}>L</div>
        )}
      </div>
      
      <Menu
        theme="light"
        mode="inline"
        defaultSelectedKeys={['dashboard']}
        items={menuItems}
        style={{ 
          borderRight: 0,
          marginTop: '16px'
        }}
      />
    </Sider>
  );
};

export default Sidebar;