using System.Threading.Tasks;
using usuario.api.Application.DTOs.Auth;
using usuario.api.Application.UseCases.Login;
using usuario.api.Domain.Resources;
using usuario.api.tests.Configurations;
using Xunit;

namespace usuario.api.tests.UseCases
{
    [Collection(nameof(InMemoryCollection))]
    public class LoginUseCaseTests(InMemoryBaseFixture fixture)
    {
        private readonly ILoginUseCase _useCase = fixture.GetService<ILoginUseCase>();

        [Trait("TestesIntegrados", "LoginUseCaseTests")]
        [Fact(DisplayName = "Login: Sucesso")]
        public async Task Login_Sucesso()
        {
            // Arrange
            var request = DadosFixture.ObterLoginRequestValido();

            // Act
            var result = await _useCase.ExecutarAsync(request);

            // Assert
            Assert.True(result.Success);
            Assert.NotNull(result.Data);
            Assert.NotEmpty(result.Data.Token);
            Assert.Equal(request.Email, result.Data.Email);
            Assert.True(result.Data.UsuarioId > 0);
        }

        [Trait("TestesIntegrados", "LoginUseCaseTests")]
        [Fact(DisplayName = "Login: Erro Email Inexistente")]
        public async Task Login_ErroEmailInexistente()
        {
            // Arrange
            var request = DadosFixture.ObterLoginRequestEmailInexistente();

            // Act
            var result = await _useCase.ExecutarAsync(request);

            // Assert
            Assert.False(result.Success);
            Assert.Null(result.Data);
            Assert.Equal(Mensagens.CredenciaisInvalidas, result.Message);
        }

        [Trait("TestesIntegrados", "LoginUseCaseTests")]
        [Fact(DisplayName = "Login: Erro Senha Incorreta")]
        public async Task Login_ErroSenhaIncorreta()
        {
            // Arrange
            var request = DadosFixture.ObterLoginRequestSenhaIncorreta();

            // Act
            var result = await _useCase.ExecutarAsync(request);

            // Assert
            Assert.False(result.Success);
            Assert.Null(result.Data);
            Assert.Equal(Mensagens.CredenciaisInvalidas, result.Message);
        }
    }
}
