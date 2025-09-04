// LojaOnline.Application/Commands/VenderProdutoCommand.cs
using LojaOnline.Application.Common;
using MediatR;
using System;

namespace LojaOnline.Application.Commands
{
    public class VenderProdutoCommand : IRequest<Result<object>>
    {
        public Guid ProdutoId { get; set; }
        public int Quantidade { get; set; }
    }
}