using System.Threading.Tasks;
using pedido.api.Domain.Repositories;

namespace pedido.api.Infra.Data
{
    public class UnitOfWork(AppDbContext context) : IUnitOfWork
    {
        public async Task CommitAsync()
        {
            await context.SaveChangesAsync();
        }
    }
}
