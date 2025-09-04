using LojaOnline.Domain.Common;
using LojaOnline.Domain.Enums;
using LojaOnline.Domain.Exceptions;
using LojaOnline.Domain.Utils;
using System;

namespace LojaOnline.Domain.Entities
{
    public abstract class Produto : EntityBase
    {
        public string Nome { get; private set; }
        public decimal Preco { get; private set; }
        public int QuantidadeEstoque { get; private set; }
        public string SKU { get; private set; }
        public TipoProduto Tipo { get; private set; }
        public DateTime DataCriacao { get; private set; }
        public bool Ativo { get; private set; }

        protected Produto() { }

        protected Produto(string nome, decimal preco, int quantidadeEstoque, string sku, TipoProduto tipo)
        {
            Nome = nome;
            Preco = preco;
            QuantidadeEstoque = quantidadeEstoque;
            SKU = sku;
            Tipo = tipo;
            DataCriacao = DateTime.UtcNow;
            Ativo = true;
            
            Validar();
        }

        public void AdicionarEstoque(int quantidade)
        {
            if (quantidade <= 0)
                throw new DomainException("A quantidade deve ser maior que zero.");
            
            QuantidadeEstoque += quantidade;
        }

        public void RemoverEstoque(int quantidade)
        {
            if (quantidade <= 0)
                throw new DomainException("A quantidade deve ser maior que zero.");
            
            if (quantidade > QuantidadeEstoque)
                throw new DomainException("Quantidade insuficiente em estoque.");
            
            QuantidadeEstoque -= quantidade;
        }

        public void Desativar()
        {
            Ativo = false;
        }

        public void Ativar()
        {
            Ativo = true;
        }

        public abstract string ExibirInformacoesCompletas();

        private void Validar()
        {
            Validacoes.ValidarSeVazio(Nome, "O nome do produto é obrigatório.");
            Validacoes.ValidarSeMenorIgualZero(Preco, "O preço deve ser maior que zero.");
            Validacoes.ValidarSeMenorQueZero(QuantidadeEstoque, "O estoque não pode ser negativo.");
            Validacoes.ValidarSeVazio(SKU, "O SKU é obrigatório.");
        }
    }
}