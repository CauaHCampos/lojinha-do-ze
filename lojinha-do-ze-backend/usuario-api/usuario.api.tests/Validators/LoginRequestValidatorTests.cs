using FluentValidation.TestHelper;
using usuario.api.Application.DTOs.Auth;
using usuario.api.Application.Validators;
using usuario.api.Domain.Resources;
using Xunit;

namespace usuario.api.tests.Validators
{
    public class LoginRequestValidatorTests
    {
        private readonly LoginRequestValidator _validator = new();

        [Fact]
        public void Validar_ComDadosValidos_NaoDeveTerErros()
        {
            var request = new LoginRequest
            {
                Email = "jose@email.com",
                Senha = "SenhaForte123!"
            };

            var result = _validator.TestValidate(request);

            result.ShouldNotHaveAnyValidationErrors();
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Validar_EmailVazio_DeveTerErro(string? emailInvalido)
        {
            var request = new LoginRequest { Email = emailInvalido };

            var result = _validator.TestValidate(request);

            result.ShouldHaveValidationErrorFor(x => x.Email)
                .WithErrorMessage(string.Format(Mensagens.CampoObrigatorio, "e-mail"));
        }

        [Fact]
        public void Validar_EmailInvalido_DeveTerErro()
        {
            var request = new LoginRequest { Email = "email_invalido" };

            var result = _validator.TestValidate(request);

            result.ShouldHaveValidationErrorFor(x => x.Email)
                .WithErrorMessage(string.Format(Mensagens.CampoInvalido, "e-mail"));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Validar_SenhaVazia_DeveTerErro(string? senhaInvalida)
        {
            var request = new LoginRequest { Senha = senhaInvalida };

            var result = _validator.TestValidate(request);

            result.ShouldHaveValidationErrorFor(x => x.Senha)
                .WithErrorMessage(string.Format(Mensagens.CampoObrigatorioFeminino, "senha"));
        }
    }
}
