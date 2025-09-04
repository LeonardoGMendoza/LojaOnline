// LojaOnline.Application/DTOs/ProdutoDto.cs
using System;

namespace LojaOnline.Application.DTOs
{
    public class ProdutoDto
    {
        public Guid Id { get; set; }
        public string Nome { get; set; }
        public decimal Preco { get; set; }
        public int QuantidadeEstoque { get; set; }
        public string SKU { get; set; }
        public string TipoProduto { get; set; } // "Eletronico", "Vestuario"
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public string Tamanho { get; set; }
        public string Cor { get; set; }
        public DateTime DataCriacao { get; set; }
        public bool EmEstoque => QuantidadeEstoque > 0;
    }
}