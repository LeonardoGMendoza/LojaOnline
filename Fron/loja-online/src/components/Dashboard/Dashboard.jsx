import React from 'react';
import { Row, Col, Card, Statistic, Progress, Table, Tag, Space, Typography } from 'antd';
import { 
  ShoppingOutlined, 
  UserOutlined, 
  DollarOutlined, 
  StockOutlined,
  ArrowUpOutlined,
  ArrowDownOutlined,
  EyeOutlined
} from '@ant-design/icons';
import './Dashboard.css';

const { Title, Text } = Typography;

const Dashboard = () => {
  // Dados de exemplo para o dashboard
  const salesData = [
    { id: 1, product: 'Notebook Dell', quantity: 2, price: 3500, date: '2023-10-15', status: 'Completed' },
    { id: 2, product: 'Mouse Wireless', quantity: 5, price: 120, date: '2023-10-16', status: 'Completed' },
    { id: 3, product: 'Teclado Mecânico', quantity: 3, price: 250, date: '2023-10-17', status: 'Pending' },
  ];

  const statsData = [
    { title: 'Vendas Totais', value: 18460, prefix: 'R$', icon: <ShoppingOutlined />, growth: 15.8 },
    { title: 'Clientes', value: 128, icon: <UserOutlined />, growth: 8.2 },
    { title: 'Receita', value: 12500, prefix: 'R$', icon: <DollarOutlined />, growth: 12.4 },
    { title: 'Estoque', value: 245, icon: <StockOutlined />, growth: -3.2 },
  ];

  const columns = [
    {
      title: 'Produto',
      dataIndex: 'product',
      key: 'product',
    },
    {
      title: 'Quantidade',
      dataIndex: 'quantity',
      key: 'quantity',
    },
    {
      title: 'Preço',
      dataIndex: 'price',
      key: 'price',
      render: (price) => `R$ ${price.toLocaleString('pt-BR')}`
    },
    {
      title: 'Data',
      dataIndex: 'date',
      key: 'date',
    },
    {
      title: 'Status',
      dataIndex: 'status',
      key: 'status',
      render: (status) => (
        <Tag color={status === 'Completed' ? 'green' : 'orange'}>
          {status}
        </Tag>
      ),
    },
    {
      title: 'Ações',
      key: 'actions',
      render: () => (
        <Button type="link" icon={<EyeOutlined />} size="small">
          Detalhes
        </Button>
      ),
    },
  ];

  return (
    <div className="fade-in">
      <Title level={2} style={{ marginBottom: 24, color: '#262626' }}>Visão Geral</Title>
      
      {/* Estatísticas */}
      <Row gutter={[16, 16]} style={{ marginBottom: 24 }}>
        {statsData.map((stat, index) => (
          <Col xs={24} sm={12} lg={6} key={index}>
            <Card className="stats-card">
              <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'flex-start' }}>
                <div>
                  <Statistic
                    title={stat.title}
                    value={stat.value}
                    prefix={stat.prefix}
                    valueStyle={{ color: 'white' }}
                  />
                  <div style={{ marginTop: 8 }}>
                    <Text style={{ color: 'rgba(255, 255, 255, 0.8)', fontSize: 12 }}>
                      {stat.growth > 0 ? (
                        <span style={{ color: '#52c41a' }}>
                          <ArrowUpOutlined /> {stat.growth}%
                        </span>
                      ) : (
                        <span style={{ color: '#ff4d4f' }}>
                          <ArrowDownOutlined /> {Math.abs(stat.growth)}%
                        </span>
                      )}{' '}
                      vs último mês
                    </Text>
                  </div>
                </div>
                <div style={{
                  background: 'rgba(255, 255, 255, 0.2)',
                  borderRadius: '50%',
                  padding: '12px',
                  display: 'flex',
                  alignItems: 'center',
                  justifyContent: 'center'
                }}>
                  {React.cloneElement(stat.icon, { 
                    style: { fontSize: '24px', color: 'white' } 
                  })}
                </div>
              </div>
            </Card>
          </Col>
        ))}
      </Row>

      <Row gutter={[16, 16]}>
        {/* Gráfico de desempenho */}
        <Col xs={24} lg={16}>
          <Card 
            title="Desempenho de Vendas" 
            className="dashboard-card"
            extra={<Text type="secondary">Últimos 30 dias</Text>}
          >
            <div className="chart-container">
              <div style={{ 
                height: '300px', 
                display: 'flex', 
                alignItems: 'center', 
                justifyContent: 'center',
                background: 'linear-gradient(135deg, #f5f7fa 0%, #c3cfe2 100%)',
                borderRadius: '8px'
              }}>
                <div style={{ textAlign: 'center' }}>
                  <Title level={4} type="secondary">Visualização do Gráfico</Title>
                  <Text type="secondary">Integração com API em andamento</Text>
                </div>
              </div>
            </div>
          </Card>
        </Col>

        {/* Metas de vendas */}
        <Col xs={24} lg={8}>
          <Card 
            title="Metas de Vendas" 
            className="dashboard-card"
          >
            <Space direction="vertical" style={{ width: '100%' }} size="large">
              <div>
                <div style={{ display: 'flex', justifyContent: 'space-between', marginBottom: 8 }}>
                  <Text>Meta Mensal</Text>
                  <Text strong>R$ 20.000 / R$ 25.000</Text>
                </div>
                <Progress percent={80} status="active" strokeColor="#52c41a" />
              </div>
              
              <div>
                <div style={{ display: 'flex', justifyContent: 'space-between', marginBottom: 8 }}>
                  <Text>Novos Clientes</Text>
                  <Text strong>45 / 60</Text>
                </div>
                <Progress percent={75} status="active" />
              </div>
              
              <div>
                <div style={{ display: 'flex', justifyContent: 'space-between', marginBottom: 8 }}>
                  <Text>Vendas de Produtos</Text>
                  <Text strong>120 / 150</Text>
                </div>
                <Progress percent={80} status="active" strokeColor="#1890ff" />
              </div>
            </Space>
          </Card>
        </Col>
      </Row>

      <Row style={{ marginTop: 24 }}>
        <Col xs={24}>
          <Card 
            title="Transações Recentes" 
            className="dashboard-card"
            extra={<Text type="secondary">Últimos 7 dias</Text>}
          >
            <Table 
              columns={columns} 
              dataSource={salesData} 
              pagination={false}
              rowKey="id"
              size="middle"
            />
          </Card>
        </Col>
      </Row>
    </div>
  );
};

export default Dashboard;