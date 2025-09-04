import React from 'react';
import { Layout, Button, Dropdown, Avatar, Space, Typography } from 'antd';
import { UserOutlined, LogoutOutlined, MenuOutlined, BellOutlined } from '@ant-design/icons';
import { useAuth } from '../../hooks/useAuth';

const { Header: AntHeader } = Layout;
const { Text } = Typography;

const Header = ({ toggleCollapsed }) => { // Removemos a prop collapsed não utilizada
  const { user, logout } = useAuth();

  const handleMenuClick = ({ key }) => {
    if (key === 'logout') {
      logout();
    }
  };

  const menuItems = [
    {
      key: 'logout',
      icon: <LogoutOutlined />,
      label: 'Sair',
    },
  ];

  return (
    <AntHeader style={{ 
      background: '#fff', 
      padding: '0 24px', 
      display: 'flex', 
      justifyContent: 'space-between', 
      alignItems: 'center',
      boxShadow: '0 1px 4px rgba(0,21,41,.08)',
      borderBottom: '1px solid #f0f0f0'
    }}>
      <div style={{ display: 'flex', alignItems: 'center' }}>
        <Button 
          type="text" 
          icon={<MenuOutlined />} 
          onClick={toggleCollapsed}
          style={{ 
            marginRight: 16,
            fontSize: '16px'
          }}
        />
        <Text strong style={{ fontSize: '20px', color: '#1890ff' }}>LojaOnline</Text>
      </div>
      
      <Space size="middle">
        <Button 
          type="text" 
          icon={<BellOutlined />} 
          style={{ fontSize: '16px' }}
        />
        <Dropdown
          menu={{
            items: menuItems,
            onClick: handleMenuClick,
          }}
          placement="bottomRight"
          trigger={['click']}
        >
          <Space style={{ cursor: 'pointer', padding: '8px 12px', borderRadius: '6px' }} className="hover-effect">
            <Avatar 
              icon={<UserOutlined />} 
              style={{ 
                backgroundColor: '#1890ff',
                cursor: 'pointer' 
              }} 
            />
            <Text strong>{user?.name || 'Usuário'}</Text>
          </Space>
        </Dropdown>
      </Space>
    </AntHeader>
  );
};

export default Header;