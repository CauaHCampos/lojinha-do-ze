using System.Threading.Tasks;

namespace pedido.api.Domain.Repositories
{
    public interface IUnitOfWork
    {
        Task CommitAsync();
    }
}
