using usuario.api.Domain.Entities;

namespace usuario.api.Domain.Interfaces
{
    public interface ITokenService
    {
        string GerarToken(UsuarioEntity usuario);
    }
}
