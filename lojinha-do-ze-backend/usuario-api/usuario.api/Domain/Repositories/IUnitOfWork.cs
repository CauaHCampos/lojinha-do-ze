using System.Threading.Tasks;

namespace usuario.api.Domain.Repositories
{
    public interface IUnitOfWork
    {
        Task CommitAsync();
    }
}
