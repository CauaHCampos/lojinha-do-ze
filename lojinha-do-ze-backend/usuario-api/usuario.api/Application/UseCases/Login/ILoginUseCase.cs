using usuario.api.Application.DTOs.Auth;
using usuario.api.Application.DTOs.Common;

namespace usuario.api.Application.UseCases.Login
{
    public interface ILoginUseCase
    {
        Task<Result<AuthResponse>> ExecutarAsync(LoginRequest request);
    }
}
