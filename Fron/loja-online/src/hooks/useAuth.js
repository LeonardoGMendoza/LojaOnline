import { useState, useEffect } from 'react';

export const useAuth = () => {
  const [user, setUser] = useState(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    // Carregar usuário do localStorage
    const userData = localStorage.getItem('user');
    const token = localStorage.getItem('authToken');
    
    if (userData && token) {
      setUser(JSON.parse(userData));
    }
    setLoading(false);
  }, []);

  const login = async (email, password) => {
    try {
      // Chamada para sua API de autenticação REAL
      const response = await fetch('https://localhost:7228/api/Auth/login', {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
        },
        body: JSON.stringify({ email, password }),
      });

      if (!response.ok) {
        const errorData = await response.json().catch(() => ({}));
        throw new Error(errorData.message || `Erro ${response.status}: ${response.statusText}`);
      }

      const loginData = await response.json();
      
      // Salva os dados no localStorage
      localStorage.setItem('user', JSON.stringify(loginData.user));
      localStorage.setItem('authToken', loginData.token);
      setUser(loginData.user);
      
      return loginData;
    } catch (error) {
      console.error('Erro no login:', error);
      throw new Error(error.message || 'Erro ao conectar com o servidor');
    }
  };

  const logout = () => {
    localStorage.removeItem('user');
    localStorage.removeItem('authToken');
    setUser(null);
  };

  const hasPermission = (requiredRole) => {
    if (!user) return false;
    
    if (requiredRole === 'admin') {
      return user.role === 'admin';
    }
    
    return true;
  };

  return {
    user,
    loading,
    login,
    logout,
    hasPermission
  };
};