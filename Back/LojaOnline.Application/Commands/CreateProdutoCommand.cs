using LojaOnline.Application.Common;
using LojaOnline.Application.DTOs;
using LojaOnline.Domain.Entities;
using LojaOnline.Domain.Enums;
using LojaOnline.Domain.Exceptions;
using LojaOnline.Domain.Interfaces;
using MediatR;
using System;

namespace LojaOnline.Application.Commands
{
    public class CreateProdutoCommand : IRequest<Result<Guid>>
    {
        public string Nome { get; set; }
        public decimal Preco { get; set; }
        public int QuantidadeEstoque { get; set; }
        public string SKU { get; set; }
        public TipoProduto Tipo { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public string Tamanho { get; set; }
        public string Cor { get; set; }
    }

    public class CreateProdutoCommandHandler : IRequestHandler<CreateProdutoCommand, Result<Guid>>
    {
        private readonly IProdutoRepository _produtoRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateProdutoCommandHandler(IProdutoRepository produtoRepository, IUnitOfWork unitOfWork)
        {
            _produtoRepository = produtoRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<Guid>> Handle(CreateProdutoCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var produtoExistente = await _produtoRepository.ObterPorSKUAsync(request.SKU);
                if (produtoExistente != null)
                    return Result<Guid>.Failure("Já existe um produto com este SKU.");

                Produto produto;

                if (request.Tipo == TipoProduto.Eletronico)
                {
                    produto = new ProdutoEletronico(
                        request.Nome, request.Preco, request.QuantidadeEstoque,
                        request.SKU, request.Marca, request.Modelo
                    );
                }
                else
                {
                    produto = new ProdutoVestuario(
                        request.Nome, request.Preco, request.QuantidadeEstoque,
                        request.SKU, request.Tamanho, request.Cor
                    );
                }

                await _produtoRepository.AdicionarAsync(produto);
                await _unitOfWork.CommitAsync();

                return Result<Guid>.Success(produto.Id);
            }
            catch (DomainException ex)
            {
                return Result<Guid>.Failure(ex.Message);
            }
            catch (Exception ex)
            {
                return Result<Guid>.Failure($"Erro ao criar produto: {ex.Message}");
            }
        }
    }
}