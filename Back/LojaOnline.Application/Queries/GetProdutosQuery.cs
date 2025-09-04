using AutoMapper;
using LojaOnline.Application.Common;
using LojaOnline.Application.DTOs;
using LojaOnline.Domain.Enums;
using LojaOnline.Domain.Interfaces;
using MediatR;
using System.Linq.Dynamic.Core;

namespace LojaOnline.Application.Queries
{
    public class GetProdutosQuery : IRequest<Result<PagedResult<ProdutoDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string Search { get; set; }
        public TipoProduto? Tipo { get; set; }
        public bool? Ativo { get; set; }
    }

    public class GetProdutosQueryHandler : IRequestHandler<GetProdutosQuery, Result<PagedResult<ProdutoDto>>>
    {
        private readonly IProdutoRepository _produtoRepository;
        private readonly IMapper _mapper;

        public GetProdutosQueryHandler(IProdutoRepository produtoRepository, IMapper mapper)
        {
            _produtoRepository = produtoRepository;
            _mapper = mapper;
        }

        public async Task<Result<PagedResult<ProdutoDto>>> Handle(GetProdutosQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var produtos = await _produtoRepository.ObterTodos(
                    request.Page, request.PageSize, request.Search, request.Tipo, request.Ativo
                );

                var produtosDto = _mapper.Map<PagedResult<ProdutoDto>>(produtos);

                return Result<PagedResult<ProdutoDto>>.Success(produtosDto);
            }
            catch (Exception ex)
            {
                return Result<PagedResult<ProdutoDto>>.Failure($"Erro ao obter produtos: {ex.Message}");
            }
        }
    }
}