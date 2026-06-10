using usuario.api.Application.DTOs.Auth;
using usuario.api.Application.DTOs.Common;

namespace usuario.api.Application.UseCases.Registro
{
    public interface IRegistrarUsuarioUseCase
    {
        Task<Result<AuthResponse>> ExecutarAsync(RegistrarUsuarioRequest request);
    }
}
