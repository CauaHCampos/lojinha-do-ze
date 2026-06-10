using produto.api.Application.DTOs.Common;

namespace produto.api.Application.UseCases.Produto
{
    public interface IBaixarEstoqueUseCase
    {
        Task<Result> ExecutarAsync(List<(int ProdutoId, int Quantidade)> itens);
    }
}
