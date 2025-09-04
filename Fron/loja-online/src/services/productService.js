// Serviço para buscar histórico de alterações de produtos
export const productService = {
  // Buscar histórico de alterações
  getProductHistory: async (productId = null) => {
    try {
      const url = productId 
        ? `https://localhost:7228/api/Products/${productId}/history`
        : 'https://localhost:7228/api/Products/history';
      
      const response = await fetch(url);
      if (!response.ok) throw new Error('Erro ao buscar histórico');
      return await response.json();
    } catch (error) {
      console.error('Erro no serviço de produtos:', error);
      throw error;
    }
  },

  // Buscar produtos
  getProducts: async () => {
    try {
      const response = await fetch('https://localhost:7228/api/Products');
      if (!response.ok) throw new Error('Erro ao buscar produtos');
      return await response.json();
    } catch (error) {
      console.error('Erro ao buscar produtos:', error);
      throw error;
    }
  },

  // Atualizar produto
  updateProduct: async (id, productData) => {
    try {
      const response = await fetch(`https://localhost:7228/api/Products/${id}`, {
        method: 'PUT',
        headers: {
          'Content-Type': 'application/json',
        },
        body: JSON.stringify(productData),
      });
      
      if (!response.ok) throw new Error('Erro ao atualizar produto');
      return await response.json();
    } catch (error) {
      console.error('Erro ao atualizar produto:', error);
      throw error;
    }
  }
};