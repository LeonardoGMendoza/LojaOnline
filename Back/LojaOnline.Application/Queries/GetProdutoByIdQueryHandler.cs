// LojaOnline.Application/Queries/GetProdutoByIdQueryHandler.cs
using AutoMapper;
using LojaOnline.Application.Common;
using LojaOnline.Application.DTOs;
using LojaOnline.Domain.Interfaces;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace LojaOnline.Application.Queries
{
    public class GetProdutoByIdQueryHandler : IRequestHandler<GetProdutoByIdQuery, Result<ProdutoDto>>
    {
        private readonly IProdutoRepository _produtoRepository;
        private readonly IMapper _mapper;

        public GetProdutoByIdQueryHandler(IProdutoRepository produtoRepository, IMapper mapper)
        {
            _produtoRepository = produtoRepository;
            _mapper = mapper;
        }

        public async Task<Result<ProdutoDto>> Handle(GetProdutoByIdQuery request, CancellationToken cancellationToken)
        {
            var produto = await _produtoRepository.ObterPorIdAsync(request.Id);

            if (produto == null)
                return Result<ProdutoDto>.Failure("Produto não encontrado.");

            if (!produto.Ativo)
                return Result<ProdutoDto>.Failure("Produto não está ativo.");

            var produtoDto = _mapper.Map<ProdutoDto>(produto);
            return Result<ProdutoDto>.Success(produtoDto);
        }
    }
}