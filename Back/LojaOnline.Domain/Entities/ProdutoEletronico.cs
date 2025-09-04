using LojaOnline.Domain.Enums;
using LojaOnline.Domain.Utils;

namespace LojaOnline.Domain.Entities
{
    public class ProdutoEletronico : Produto
    {
        public string Marca { get; private set; }
        public string Modelo { get; private set; }

        
        public ProdutoEletronico(string nome, decimal preco, int quantidadeEstoque, string sku,
                               string marca, string modelo)
            : base(nome, preco, quantidadeEstoque, sku, TipoProduto.Eletronico)
        {
            Marca = marca;
            Modelo = modelo;

            Validar();
        }

        public override string ExibirInformacoesCompletas()
        {
            return $"Eletrônico: {Nome} - {Marca} {Modelo} - R${Preco} - Estoque: {QuantidadeEstoque}";
        }

        private void Validar()
        {
            Validacoes.ValidarSeVazio(Marca, "A marca é obrigatória para eletrônicos.");
            Validacoes.ValidarSeVazio(Modelo, "O modelo é obrigatório para eletrônicos.");
        }
    }
}