using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using usuario.api.Application.DTOs.Auth;
using usuario.api.Application.UseCases.Login;
using usuario.api.Application.UseCases.Registro;

namespace usuario.api.Api.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController(
        IRegistrarUsuarioUseCase registrarUsuarioUseCase,
        ILoginUseCase loginUseCase) : BaseController
    {
        [HttpPost("register")]
        [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Registrar([FromBody] RegistrarUsuarioRequest request)
            => Response(await registrarUsuarioUseCase.ExecutarAsync(request));

        [HttpPost("login")]
        [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
            => Response(await loginUseCase.ExecutarAsync(request));
    }
}
