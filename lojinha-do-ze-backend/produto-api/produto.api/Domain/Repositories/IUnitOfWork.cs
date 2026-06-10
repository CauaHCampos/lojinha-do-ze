using System.Threading.Tasks;

namespace produto.api.Domain.Repositories
{
    public interface IUnitOfWork
    {
        Task CommitAsync();
    }
}
