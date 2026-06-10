using System.Threading.Tasks;

namespace pagamento.api.Domain.Repositories
{
    public interface IUnitOfWork
    {
        Task CommitAsync();
    }
}
