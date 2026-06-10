using System.Threading.Tasks;
using usuario.api.Domain.Repositories;

namespace usuario.api.Infra.Data
{
    public class UnitOfWork(AppDbContext context) : IUnitOfWork
    {
        public async Task CommitAsync()
        {
            await context.SaveChangesAsync();
        }
    }
}
