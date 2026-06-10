using System.Threading.Tasks;
using pedido.api.Domain.Entities;

namespace pedido.api.Domain.Repositories
{
    public interface IPedidoRepository
    {
        Task<PedidoEntity?> ObterPorIdAsync(int id);
        Task AdicionarAsync(PedidoEntity pedido);
        Task AtualizarAsync(PedidoEntity pedido);
    }
}
