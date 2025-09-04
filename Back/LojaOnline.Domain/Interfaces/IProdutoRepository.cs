// LojaOnline.Domain/Interfaces/IProdutoRepository.cs
using LojaOnline.Domain.Common;
using LojaOnline.Domain.Entities;
using LojaOnline.Domain.Enums;
using System.Linq.Dynamic.Core;

namespace LojaOnline.Domain.Interfaces
{
    public interface IProdutoRepository
    {
        // Métodos básicos de CRUD
        Task<Produto> ObterPorIdAsync(Guid id);
        Task<Produto> ObterPorSKUAsync(string sku);
        Task AdicionarAsync(Produto produto);
        void Atualizar(Produto produto);
        void Remover(Produto produto);

        // Métodos de consulta
        Task<PagedResult<Produto>> ObterTodos(int page, int pageSize, string search = null,
            TipoProduto? tipo = null, bool? ativo = null);

        Task<IEnumerable<Produto>> ObterProdutosPorTipoAsync(TipoProduto tipo);
        Task<bool> ExisteSKUAsync(string sku);
        Task<bool> ExisteSKUComIdDiferenteAsync(string sku, Guid id);

        // Métodos adicionais úteis
        Task<IEnumerable<Produto>> ObterProdutosAtivosAsync();
        Task<IEnumerable<Produto>> ObterProdutosComEstoqueBaixoAsync(int estoqueMinimo = 5);
    }
}