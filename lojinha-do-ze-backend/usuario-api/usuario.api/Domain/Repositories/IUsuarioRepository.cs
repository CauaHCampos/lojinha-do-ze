#nullable enable
using System.Threading.Tasks;
using usuario.api.Domain.Entities;

namespace usuario.api.Domain.Repositories
{
    public interface IUsuarioRepository
    {
        Task<UsuarioEntity?> ObterPorEmailAsync(string email);
        Task AdicionarAsync(UsuarioEntity usuario);
        Task<bool> ExisteEmailAsync(string email);
    }
}
