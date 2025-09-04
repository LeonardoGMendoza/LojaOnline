// LojaOnline.Domain/Entities/ItemVenda.cs
using LojaOnline.Domain.Common;
using LojaOnline.Domain.Exceptions;

namespace LojaOnline.Domain.Entities
{
    public class ItemVenda : EntityBase
    {
        public Guid VendaId { get; private set; }
        public Venda Venda { get; private set; }
        public Guid ProdutoId { get; private set; }
        public Produto Produto { get; private set; }
        public int Quantidade { get; private set; }
        public decimal PrecoUnitario { get; private set; }
        public decimal Subtotal => Quantidade * PrecoUnitario;

        // Construtor para Entity Framework (protected)
        protected ItemVenda() { }

        public ItemVenda(Guid produtoId, int quantidade, decimal precoUnitario)
        {
            ProdutoId = produtoId;
            Quantidade = quantidade;
            PrecoUnitario = precoUnitario;

            Validar();
        }

        public void AtualizarQuantidade(int novaQuantidade)
        {
            if (novaQuantidade <= 0)
                throw new DomainException("A quantidade deve ser maior que zero.");

            Quantidade = novaQuantidade;
        }

        private void Validar()
        {
            if (ProdutoId == Guid.Empty)
                throw new DomainException("ID do produto é obrigatório.");

            if (Quantidade <= 0)
                throw new DomainException("A quantidade deve ser maior que zero.");

            if (PrecoUnitario <= 0)
                throw new DomainException("O preço unitário deve ser maior que zero.");
        }
    }
}