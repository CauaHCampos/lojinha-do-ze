using System.Threading.Tasks;
using pagamento.api.Domain.Repositories;

namespace pagamento.api.Infra.Data
{
    public class UnitOfWork(AppDbContext context) : IUnitOfWork
    {
        public async Task CommitAsync()
        {
            await context.SaveChangesAsync();
        }
    }
}
