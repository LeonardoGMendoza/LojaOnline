// LojaOnline.Application/Commands/VenderProdutoCommandHandler.cs
using LojaOnline.Application.Common;
using LojaOnline.Domain.Interfaces;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace LojaOnline.Application.Commands
{
    public class VenderProdutoCommandHandler : IRequestHandler<VenderProdutoCommand, Result<object>>
    {
        private readonly IProdutoRepository _produtoRepository;

        public VenderProdutoCommandHandler(IProdutoRepository produtoRepository)
        {
            _produtoRepository = produtoRepository;
        }

        public async Task<Result<object>> Handle(VenderProdutoCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var produto = await _produtoRepository.ObterPorIdAsync(request.ProdutoId);

                if (produto == null)
                    return Result<object>.Failure("Produto não encontrado.");

                if (!produto.Ativo)
                    return Result<object>.Failure("Produto não está ativo.");

                if (request.Quantidade <= 0)
                    return Result<object>.Failure("Quantidade deve ser maior que zero.");

                if (produto.QuantidadeEstoque < request.Quantidade)
                    return Result<object>.Failure("Quantidade em estoque insuficiente.");

                // Realiza a venda (remove do estoque)
                produto.RemoverEstoque(request.Quantidade);
                _produtoRepository.Atualizar(produto);

                return Result<object>.Success(new
                {
                    Message = "Venda realizada com sucesso!",
                    Produto = produto.Nome,
                    QuantidadeVendida = request.Quantidade,
                    NovoEstoque = produto.QuantidadeEstoque
                });
            }
            catch (Exception ex)
            {
                return Result<object>.Failure($"Erro ao vender produto: {ex.Message}");
            }
        }
    }
}