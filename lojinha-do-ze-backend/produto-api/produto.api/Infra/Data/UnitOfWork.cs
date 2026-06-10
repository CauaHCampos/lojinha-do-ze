using System.Threading.Tasks;
using produto.api.Domain.Repositories;

namespace produto.api.Infra.Data
{
    public class UnitOfWork(AppDbContext context) : IUnitOfWork
    {
        public async Task CommitAsync()
        {
            await context.SaveChangesAsync();
        }
    }
}
