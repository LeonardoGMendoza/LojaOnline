// LojaOnline.Application/Commands/DeleteProdutoCommand.cs
using LojaOnline.Application.Common;
using MediatR;
using System;

namespace LojaOnline.Application.Commands
{
    public class DeleteProdutoCommand : IRequest<Result<bool>>
    {
        public Guid Id { get; set; }
    }
}