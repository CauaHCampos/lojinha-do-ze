using System.Threading.Tasks;
using produto.api.Application.DTOs.Common;
using produto.api.Application.DTOs.Produto;

namespace produto.api.Application.UseCases.Produto
{
    public interface IObterProdutosHomeUseCase
    {
        Task<Result<PagedProdutosResponse>> ExecutarAsync(int page, int pageSize);
    }
}
