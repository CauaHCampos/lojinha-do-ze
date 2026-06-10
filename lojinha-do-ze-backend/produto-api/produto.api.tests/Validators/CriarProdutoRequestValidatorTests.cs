using FluentValidation.TestHelper;
using produto.api.Application.DTOs.Produto;
using produto.api.Application.Validators;
using produto.api.Domain.Resources;
using Xunit;

namespace produto.api.tests.Validators
{
    public class CriarProdutoRequestValidatorTests
    {
        private readonly CriarProdutoRequestValidator _validator = new();

        [Fact]
        public void Validar_ComDadosValidos_NaoDeveTerErros()
        {
            var request = new CriarProdutoRequest
            {
                Nome = "Notebook Gamer",
                Preco = 5000.00m,
                QuantidadeEstoque = 5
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
            var request = new CriarProdutoRequest { Nome = nomeInvalido! };

            var result = _validator.TestValidate(request);

            result.ShouldHaveValidationErrorFor(x => x.Nome)
                .WithErrorMessage(string.Format(Mensagens.CampoObrigatorio, "nome"));
        }

        [Fact]
        public void Validar_NomeExcedendoLimite_DeveTerErro()
        {
            var request = new CriarProdutoRequest { Nome = new string('A', 151) };

            var result = _validator.TestValidate(request);

            result.ShouldHaveValidationErrorFor(x => x.Nome)
                .WithErrorMessage(string.Format(Mensagens.CampoExcedeLimite, "nome", 150));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-5)]
        public void Validar_PrecoInvalido_DeveTerErro(decimal precoInvalido)
        {
            var request = new CriarProdutoRequest { Preco = precoInvalido };

            var result = _validator.TestValidate(request);

            result.ShouldHaveValidationErrorFor(x => x.Preco)
                .WithErrorMessage(string.Format(Mensagens.CampoValorMinimo, "preço", 0));
        }

        [Fact]
        public void Validar_EstoqueNegativo_DeveTerErro()
        {
            var request = new CriarProdutoRequest { QuantidadeEstoque = -2 };

            var result = _validator.TestValidate(request);

            result.ShouldHaveValidationErrorFor(x => x.QuantidadeEstoque)
                .WithErrorMessage(string.Format(Mensagens.CampoValorMinimo, "estoque", -1));
        }
    }
}
