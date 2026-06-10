using System.Linq;
using System.Threading.Tasks;
using produto.api.Application.DTOs.Common;
using produto.api.Application.DTOs.Produto;
using produto.api.Domain.Repositories;

namespace produto.api.Application.UseCases.Produto
{
    public class ObterProdutosHomeUseCase(IProdutoRepository repository) : IObterProdutosHomeUseCase
    {
        public async Task<Result<PagedProdutosResponse>> ExecutarAsync(int page, int pageSize)
        {
            if (page <= 0)
                return Result<PagedProdutosResponse>.Error("A página deve ser maior que zero.");

            if (pageSize <= 0)
                return Result<PagedProdutosResponse>.Error("O tamanho da página deve ser maior que zero.");

            var (itens, totalCount) = await repository.ObterPaginadoAsync(page, pageSize);

            var produtoResponses = itens.Select(p => new ProdutoResponse
            {
                Id = p.Id,
                Nome = p.Nome,
                Descricao = p.Descricao,
                Preco = p.Preco,
                QuantidadeEstoque = p.QuantidadeEstoque,
                Ativo = p.Ativo,
                ImagemUrl = p.ImagemUrl
            });

            var response = new PagedProdutosResponse
            {
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize,
                Itens = produtoResponses
            };

            return Result<PagedProdutosResponse>.Ok(response);
        }
    }
}
