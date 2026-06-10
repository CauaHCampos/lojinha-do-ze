using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using pedido.api.Domain.Entities;
using pedido.api.Domain.Repositories;
using pedido.api.Infra.Data;

namespace pedido.api.Infra.Repositories
{
    public class PedidoRepository(AppDbContext context) : IPedidoRepository
    {
        public async Task<PedidoEntity?> ObterPorIdAsync(int id)
        {
            return await context.Pedidos
                .Include(p => p.Itens)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task AdicionarAsync(PedidoEntity pedido)
        {
            await context.Pedidos.AddAsync(pedido);
        }

        public async Task AtualizarAsync(PedidoEntity pedido)
        {
            context.Pedidos.Update(pedido);
        }
    }
}
