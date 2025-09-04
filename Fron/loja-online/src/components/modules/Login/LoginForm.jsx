import React, { useState } from 'react';
import { Form, Input, Button, Card, message, Typography, Alert, Spin } from 'antd';
import { UserOutlined, LockOutlined, ShoppingOutlined, LoginOutlined } from '@ant-design/icons';
import { useAuth } from '../../../hooks/useAuth';
import './LoginForm.css';

const { Title, Text } = Typography;

const LoginForm = () => {
  const { login } = useAuth();
  const [loading, setLoading] = useState(false);
  const [form] = Form.useForm();

  const onFinish = async (values) => {
    setLoading(true);
    try {
      await login(values.email, values.password);
      message.success('Login realizado com sucesso!');
    } catch (error) {
      message.error(error.message);
    } finally {
      setLoading(false);
    }
  };

  // Dados de teste para desenvolvimento
  const fillTestCredentials = (type) => {
    if (type === 'admin') {
      form.setFieldsValue({
        email: 'admin@loja.com',
        password: 'admin123'
      });
    } else {
      form.setFieldsValue({
        email: 'user@loja.com', 
        password: 'user123'
      });
    }
  };

  return (
    <div className="login-container">
      <div className="login-background">
        <div className="login-overlay"></div>
      </div>
      
      <Card className="login-card">
        <div className="login-header">
          <div className="logo-icon">
            <ShoppingOutlined />
          </div>
          <Title level={2} style={{ margin: '16px 0 8px 0', color: '#1890ff' }}>
            LojaOnline
          </Title>
          <Text type="secondary">Sistema de Gestão Comercial</Text>
        </div>

        <Alert
          message="Modo de Desenvolvimento"
          description="Use as credenciais de teste abaixo"
          type="info"
          showIcon
          style={{ marginBottom: 24 }}
        />

        <div style={{ marginBottom: 16, display: 'flex', gap: '8px' }}>
          <Button size="small" onClick={() => fillTestCredentials('admin')}>
            Admin Teste
          </Button>
          <Button size="small" onClick={() => fillTestCredentials('user')}>
            User Teste
          </Button>
        </div>

        <Form
          form={form}
          name="login"
          onFinish={onFinish}
          autoComplete="off"
          layout="vertical"
          className="login-form"
          initialValues={{
            email: '',
            password: ''
          }}
        >
          <Form.Item
            label="Email"
            name="email"
            rules={[
              { required: true, message: 'Por favor, insira seu email!' },
              { type: 'email', message: 'Email inválido!' }
            ]}
          >
            <Input 
              prefix={<UserOutlined style={{ color: '#1890ff' }} />} 
              placeholder="seu@email.com" 
              size="large"
              className="login-input"
              disabled={loading}
            />
          </Form.Item>

          <Form.Item
            label="Senha"
            name="password"
            rules={[{ required: true, message: 'Por favor, insira sua senha!' }]}
          >
            <Input.Password 
              prefix={<LockOutlined style={{ color: '#1890ff' }} />} 
              placeholder="Sua senha" 
              size="large"
              className="login-input"
              disabled={loading}
            />
          </Form.Item>

          <Form.Item>
            <Button 
              type="primary" 
              htmlType="submit" 
              loading={loading}
              size="large"
              block
              className="login-button"
              icon={<LoginOutlined />}
            >
              {loading ? 'Entrando...' : 'Entrar'}
            </Button>
          </Form.Item>
        </Form>

        <div className="login-footer">
          <Text type="secondary" style={{ fontSize: '12px' }}>
            © 2024 LojaOnline - Sistema de Gestão
          </Text>
        </div>
      </Card>
    </div>
  );
};

export default LoginForm;