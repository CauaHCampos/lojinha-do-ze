using FluentValidation.TestHelper;
using pedido.api.Application.DTOs.Pedido;
using pedido.api.Application.Validators;
using pedido.api.Domain.Resources;
using Xunit;

namespace pedido.api.tests.Validators
{
    public class CriarPedidoRequestValidatorTests
    {
        private readonly CriarPedidoRequestValidator _validator = new();

        [Fact]
        public void Validar_ComDadosValidos_NaoDeveTerErros()
        {
            var request = new CriarPedidoRequest
            {
                UsuarioId = 1,
                Itens = new System.Collections.Generic.List<CriarPedidoItemDto>
                {
                    new CriarPedidoItemDto { ProdutoId = 1, Quantidade = 2 }
                }
            };

            var result = _validator.TestValidate(request);

            result.ShouldNotHaveAnyValidationErrors();
        }

        [Fact]
        public void Validar_UsuarioIdInvalido_DeveTerErro()
        {
            var request = new CriarPedidoRequest { UsuarioId = 0 };

            var result = _validator.TestValidate(request);

            result.ShouldHaveValidationErrorFor(x => x.UsuarioId)
                .WithErrorMessage(string.Format(Mensagens.CampoValorMinimo, "ID do usuário", 0));
        }

        [Fact]
        public void Validar_ItensVazio_DeveTerErro()
        {
            var request = new CriarPedidoRequest { Itens = new System.Collections.Generic.List<CriarPedidoItemDto>() };

            var result = _validator.TestValidate(request);

            result.ShouldHaveValidationErrorFor(x => x.Itens)
                .WithErrorMessage(string.Format(Mensagens.CampoObrigatorioFeminino, "lista de itens"));
        }
    }
}
