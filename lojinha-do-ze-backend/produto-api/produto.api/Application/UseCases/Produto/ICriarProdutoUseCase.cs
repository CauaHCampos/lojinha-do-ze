using System.Threading.Tasks;
using produto.api.Application.DTOs.Common;
using produto.api.Application.DTOs.Produto;

namespace produto.api.Application.UseCases.Produto
{
    public interface ICriarProdutoUseCase
    {
        Task<Result<ProdutoResponse>> ExecutarAsync(CriarProdutoRequest request);
    }
}
