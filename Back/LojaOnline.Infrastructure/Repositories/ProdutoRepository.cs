// LojaOnline.Infrastructure/Repositories/ProdutoRepository.cs
using LojaOnline.Domain.Common;
using LojaOnline.Domain.Entities;
using LojaOnline.Domain.Enums;
using LojaOnline.Domain.Interfaces;
using LojaOnline.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace LojaOnline.Infrastructure.Repositories
{
    public class ProdutoRepository : IProdutoRepository
    {
        private readonly ApplicationDbContext _context;

        public ProdutoRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public Task AdicionarAsync(Produto produto)
        {
            throw new NotImplementedException();
        }

        public void Atualizar(Produto produto)
        {
            throw new NotImplementedException();
        }

        public Task<bool> ExisteSKUAsync(string sku)
        {
            throw new NotImplementedException();
        }

        public Task<bool> ExisteSKUComIdDiferenteAsync(string sku, Guid id)
        {
            throw new NotImplementedException();
        }

        public Task<Produto> ObterPorIdAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public Task<Produto> ObterPorSKUAsync(string sku)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Produto>> ObterProdutosAtivosAsync()
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Produto>> ObterProdutosComEstoqueBaixoAsync(int estoqueMinimo = 5)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Produto>> ObterProdutosPorTipoAsync(TipoProduto tipo)
        {
            throw new NotImplementedException();
        }

        public Task<PagedResult<Produto>> ObterTodos(int page, int pageSize, string search = null, TipoProduto? tipo = null, bool? ativo = null)
        {
            throw new NotImplementedException();
        }

        public void Remover(Produto produto)
        {
            throw new NotImplementedException();
        }
    }
}