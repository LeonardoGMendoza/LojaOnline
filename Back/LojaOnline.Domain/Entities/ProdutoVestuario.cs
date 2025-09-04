// LojaOnline.Domain/Entities/ProdutoVestuario.cs
using LojaOnline.Domain.Enums;
using LojaOnline.Domain.Exceptions;
using LojaOnline.Domain.Utils;

namespace LojaOnline.Domain.Entities
{
    public class ProdutoVestuario : Produto 
    {
        public string Tamanho { get; private set; }
        public string Cor { get; private set; }

        public ProdutoVestuario(string nome, decimal preco, int quantidadeEstoque, string sku,
                              string tamanho, string cor)
            : base(nome, preco, quantidadeEstoque, sku, TipoProduto.Vestuario)
        {
            Tamanho = tamanho;
            Cor = cor;

            Validar();
        }

        public override string ExibirInformacoesCompletas()
        {
            return $"Vestuário: {Nome} - Tamanho: {Tamanho} - Cor: {Cor} - R${Preco} - Estoque: {QuantidadeEstoque}";
        }

        private void Validar()
        {
            Validacoes.ValidarSeVazio(Tamanho, "O tamanho é obrigatório para vestuário.");
            Validacoes.ValidarSeVazio(Cor, "A cor é obrigatória para vestuário.");
        }
    }
}