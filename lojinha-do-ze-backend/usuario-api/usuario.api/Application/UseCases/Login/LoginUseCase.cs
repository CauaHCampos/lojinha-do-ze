using FluentValidation;
using usuario.api.Application.DTOs.Auth;
using usuario.api.Application.DTOs.Common;
using usuario.api.Domain.Interfaces;
using usuario.api.Domain.Repositories;
using usuario.api.Domain.Resources;

namespace usuario.api.Application.UseCases.Login
{
    public class LoginUseCase(
        IUsuarioRepository usuarioRepository,
        IPasswordHasher passwordHasher,
        ITokenService tokenService,
        IValidator<LoginRequest> validator) : ILoginUseCase
    {
        public async Task<Result<AuthResponse>> ExecutarAsync(LoginRequest request)
        {
            var validationResult = await validator.ValidateAsync(request);
            if (!validationResult.IsValid)
                return Result<AuthResponse>.Error(validationResult.Errors[0].ErrorMessage);

            var usuario = await usuarioRepository.ObterPorEmailAsync(request.Email);
            if (usuario == null)
                return Result<AuthResponse>.Error(Mensagens.CredenciaisInvalidas);

            var senhaValida = passwordHasher.Verify(request.Senha, usuario.SenhaHash);
            if (!senhaValida)
                return Result<AuthResponse>.Error(Mensagens.CredenciaisInvalidas);

            var token = tokenService.GerarToken(usuario);

            var authResponse = new AuthResponse
            {
                Token = token,
                UsuarioId = usuario.Id,
                Nome = usuario.Nome,
                Email = usuario.Email
            };

            return Result<AuthResponse>.Ok(authResponse);
        }
    }
}
