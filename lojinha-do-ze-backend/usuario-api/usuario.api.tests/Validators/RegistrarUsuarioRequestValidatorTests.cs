using FluentValidation.TestHelper;
using usuario.api.Application.DTOs.Auth;
using usuario.api.Application.Validators;
using usuario.api.Domain.Resources;
using Xunit;

namespace usuario.api.tests.Validators
{
    public class RegistrarUsuarioRequestValidatorTests
    {
        private readonly RegistrarUsuarioRequestValidator _validator = new();

        [Fact]
        public void Validar_ComDadosValidos_NaoDeveTerErros()
        {
            var request = new RegistrarUsuarioRequest
            {
                Nome = "José da Silva",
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
        public void Validar_NomeVazio_DeveTerErro(string? nomeInvalido)
        {
            var request = new RegistrarUsuarioRequest { Nome = nomeInvalido };

            var result = _validator.TestValidate(request);

            result.ShouldHaveValidationErrorFor(x => x.Nome)
                .WithErrorMessage(string.Format(Mensagens.CampoObrigatorio, "nome"));
        }

        [Fact]
        public void Validar_NomeExcedendoLimite_DeveTerErro()
        {
            var request = new RegistrarUsuarioRequest { Nome = new string('A', 101) };

            var result = _validator.TestValidate(request);

            result.ShouldHaveValidationErrorFor(x => x.Nome)
                .WithErrorMessage(string.Format(Mensagens.CampoExcedeLimite, "nome", 100));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Validar_EmailVazio_DeveTerErro(string? emailInvalido)
        {
            var request = new RegistrarUsuarioRequest { Email = emailInvalido };

            var result = _validator.TestValidate(request);

            result.ShouldHaveValidationErrorFor(x => x.Email)
                .WithErrorMessage(string.Format(Mensagens.CampoObrigatorio, "e-mail"));
        }

        [Fact]
        public void Validar_EmailInvalido_DeveTerErro()
        {
            var request = new RegistrarUsuarioRequest { Email = "email_invalido" };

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
            var request = new RegistrarUsuarioRequest { Senha = senhaInvalida };

            var result = _validator.TestValidate(request);

            result.ShouldHaveValidationErrorFor(x => x.Senha)
                .WithErrorMessage(string.Format(Mensagens.CampoObrigatorioFeminino, "senha"));
        }

        [Fact]
        public void Validar_SenhaCurta_DeveTerErro()
        {
            var request = new RegistrarUsuarioRequest { Senha = "12345" };

            var result = _validator.TestValidate(request);

            result.ShouldHaveValidationErrorFor(x => x.Senha)
                .WithErrorMessage(string.Format(Mensagens.CampoMinimoCaracteres, "senha", 6));
        }
    }
}
