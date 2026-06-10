using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using usuario.api.Application.DTOs.Auth;
using usuario.api.Application.UseCases.Registro;
using usuario.api.Domain.Interfaces;
using usuario.api.Domain.Resources;
using usuario.api.tests.Configurations;
using Xunit;

namespace usuario.api.tests.UseCases
{
    [Collection(nameof(InMemoryCollection))]
    public class RegistrarUsuarioUseCaseTests(InMemoryBaseFixture fixture)
    {
        private readonly IRegistrarUsuarioUseCase _useCase = fixture.GetService<IRegistrarUsuarioUseCase>();
        private readonly IPasswordHasher _passwordHasher = fixture.GetService<IPasswordHasher>();

        [Trait("TestesIntegrados", "RegistrarUsuarioUseCaseTests")]
        [Fact(DisplayName = "RegistrarUsuario: Sucesso")]
        public async Task RegistrarUsuario_Sucesso()
        {
            // Arrange
            var request = DadosFixture.ObterRegistrarUsuarioRequestValido();

            // Act
            var result = await _useCase.ExecutarAsync(request);

            // Assert
            Assert.True(result.Success);
            Assert.NotNull(result.Data);
            Assert.NotEmpty(result.Data.Token);
            Assert.Equal(request.Nome, result.Data.Nome);
            Assert.Equal(request.Email, result.Data.Email);
            Assert.True(result.Data.UsuarioId > 0);

            // Verificar no Banco de Dados SQLite em memória
            var usuarioNoBanco = await fixture.DbContext.Usuarios
                .FirstOrDefaultAsync(u => u.Id == result.Data.UsuarioId);

            Assert.NotNull(usuarioNoBanco);
            Assert.Equal(request.Nome, usuarioNoBanco.Nome);
            Assert.Equal(request.Email, usuarioNoBanco.Email);
            Assert.True(_passwordHasher.Verify(request.Senha, usuarioNoBanco.SenhaHash));
        }

        [Trait("TestesIntegrados", "RegistrarUsuarioUseCaseTests")]
        [Fact(DisplayName = "RegistrarUsuario: Erro Email Duplicado")]
        public async Task RegistrarUsuario_ErroEmailDuplicado()
        {
            // Arrange
            var requestNovoComEmailDuplicado = DadosFixture.ObterRegistrarUsuarioRequestDuplicado();

            // Act
            var result = await _useCase.ExecutarAsync(requestNovoComEmailDuplicado);

            // Assert
            Assert.False(result.Success);
            Assert.Null(result.Data);
            Assert.Equal(Mensagens.EmailJaEmUso, result.Message);
        }
    }
}
