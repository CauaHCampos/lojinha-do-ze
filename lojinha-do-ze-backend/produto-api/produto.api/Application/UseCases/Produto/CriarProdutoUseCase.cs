using System.Threading.Tasks;
using FluentValidation;
using produto.api.Application.DTOs.Common;
using produto.api.Application.DTOs.Produto;
using produto.api.Domain.Entities;
using produto.api.Domain.Repositories;

namespace produto.api.Application.UseCases.Produto
{
    public class CriarProdutoUseCase(
        IProdutoRepository produtoRepository,
        IValidator<CriarProdutoRequest> validator,
        IUnitOfWork unitOfWork) : ICriarProdutoUseCase
    {
        public async Task<Result<ProdutoResponse>> ExecutarAsync(CriarProdutoRequest request)
        {
            var validationResult = await validator.ValidateAsync(request);
            if (!validationResult.IsValid)
                return Result<ProdutoResponse>.Error(validationResult.Errors[0].ErrorMessage);

            var produto = new ProdutoEntity(request.Nome, request.Descricao, request.Preco, request.QuantidadeEstoque);

            await produtoRepository.AdicionarAsync(produto);
            await unitOfWork.CommitAsync();

            var response = new ProdutoResponse
            {
                Id = produto.Id,
                Nome = produto.Nome,
                Descricao = produto.Descricao,
                Preco = produto.Preco,
                QuantidadeEstoque = produto.QuantidadeEstoque,
                Ativo = produto.Ativo
            };

            return Result<ProdutoResponse>.Ok(response);
        }
    }
}
