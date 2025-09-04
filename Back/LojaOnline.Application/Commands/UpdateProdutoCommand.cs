// LojaOnline.Application/Commands/UpdateProdutoCommand.cs
using LojaOnline.Application.Common;
using LojaOnline.Domain.Enums;
using MediatR;
using System;

namespace LojaOnline.Application.Commands
{
    public class UpdateProdutoCommand : IRequest<Result<object>> // ✅ Mude para object
    {
        public Guid Id { get; set; }
        public string Nome { get; set; }
        public decimal Preco { get; set; }
        public int QuantidadeEstoque { get; set; }
        public string SKU { get; set; }
        public TipoProduto Tipo { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public string Tamanho { get; set; }
        public string Cor { get; set; }
        public bool Ativo { get; set; }
    }
}