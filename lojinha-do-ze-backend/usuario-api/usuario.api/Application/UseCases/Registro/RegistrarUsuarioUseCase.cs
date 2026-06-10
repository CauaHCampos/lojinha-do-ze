using FluentValidation;
using usuario.api.Application.DTOs.Auth;
using usuario.api.Application.DTOs.Common;
using usuario.api.Domain.Entities;
using usuario.api.Domain.Interfaces;
using usuario.api.Domain.Repositories;
using usuario.api.Domain.Resources;

namespace usuario.api.Application.UseCases.Registro
{
    public class RegistrarUsuarioUseCase(
        IUsuarioRepository usuarioRepository,
        IPasswordHasher passwordHasher,
        ITokenService tokenService,
        IValidator<RegistrarUsuarioRequest> validator,
        IUnitOfWork unitOfWork) : IRegistrarUsuarioUseCase
    {
        public async Task<Result<AuthResponse>> ExecutarAsync(RegistrarUsuarioRequest request)
        {
            var validationResult = await validator.ValidateAsync(request);
            if (!validationResult.IsValid)
                return Result<AuthResponse>.Error(validationResult.Errors[0].ErrorMessage);

            var emailJaExiste = await usuarioRepository.ExisteEmailAsync(request.Email);
            if (emailJaExiste)
                return Result<AuthResponse>.Error(Mensagens.EmailJaEmUso);

            var senhaHash = passwordHasher.Hash(request.Senha);

            var usuario = new UsuarioEntity(request.Nome, request.Email, senhaHash);

            await usuarioRepository.AdicionarAsync(usuario);
            await unitOfWork.CommitAsync();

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
