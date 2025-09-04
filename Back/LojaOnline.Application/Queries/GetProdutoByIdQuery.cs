// LojaOnline.Application/Queries/GetProdutoByIdQuery.cs
using LojaOnline.Application.Common;
using LojaOnline.Application.DTOs;
using MediatR;
using System;

namespace LojaOnline.Application.Queries
{
    public class GetProdutoByIdQuery : IRequest<Result<ProdutoDto>> // ✅ Use Result<T>
    {
        public Guid Id { get; set; }
    }
}