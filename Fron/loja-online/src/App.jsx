import React, { useState } from 'react';
import { Layout, ConfigProvider } from 'antd';
import { useAuth } from './hooks/useAuth';
import Header from './components/Layout/Header';
import Sidebar from './components/Layout/Sidebar';
import LoginForm from './components/modules/Login/LoginForm';
import Dashboard from './components/Dashboard/Dashboard';
import './App.css';

const { Content } = Layout;

function App() {
  const [collapsed, setCollapsed] = useState(false);
  const { user, loading } = useAuth();

  if (loading) {
    return (
      <div style={{ 
        display: 'flex', 
        justifyContent: 'center', 
        alignItems: 'center', 
        height: '100vh',
        background: 'linear-gradient(135deg, #667eea 0%, #764ba2 100%)'
      }}>
        <div style={{ 
          padding: '40px', 
          background: 'rgba(255, 255, 255, 0.9)', 
          borderRadius: '12px',
          textAlign: 'center'
        }}>
          <h2 style={{ color: '#1890ff', marginBottom: '20px' }}>LojaOnline</h2>
          <p>Carregando...</p>
        </div>
      </div>
    );
  }

  if (!user) {
    return <LoginForm />;
  }

  return (
    <ConfigProvider
      theme={{
        token: {
          colorPrimary: '#1890ff',
          borderRadius: 8,
        },
      }}
    >
      <Layout style={{ minHeight: '100vh', background: '#f0f2f5' }}>
        <Sidebar collapsed={collapsed} />
        <Layout style={{ 
          marginLeft: collapsed ? 80 : 250, 
          transition: 'margin-left 0.2s',
        }}>
          <Header toggleCollapsed={() => setCollapsed(!collapsed)} />
          <Content style={{ 
            margin: '24px 16px', 
            padding: 24, 
            minHeight: 280,
          }}>
            <Dashboard />
          </Content>
        </Layout>
      </Layout>
    </ConfigProvider>
  );
}

export default App;