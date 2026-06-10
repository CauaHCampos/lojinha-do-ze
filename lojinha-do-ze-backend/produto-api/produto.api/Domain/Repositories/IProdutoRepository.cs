using System.Threading.Tasks;
using produto.api.Domain.Entities;

namespace produto.api.Domain.Repositories
{
    public interface IProdutoRepository
    {
        Task<ProdutoEntity?> ObterPorIdAsync(int id);
        Task AdicionarAsync(ProdutoEntity produto);
        Task AtualizarAsync(ProdutoEntity produto);
        Task<(System.Collections.Generic.IEnumerable<ProdutoEntity> Itens, int TotalCount)> ObterPaginadoAsync(int page, int pageSize);
    }
}
