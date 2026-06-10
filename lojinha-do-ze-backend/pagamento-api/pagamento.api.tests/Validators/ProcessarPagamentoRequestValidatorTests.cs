using FluentValidation.TestHelper;
using pagamento.api.Application.DTOs.Pagamento;
using pagamento.api.Application.Validators;
using pagamento.api.Domain.Resources;
using Xunit;

namespace pagamento.api.tests.Validators
{
    public class ProcessarPagamentoRequestValidatorTests
    {
        private readonly ProcessarPagamentoRequestValidator _validator = new();

        [Fact]
        public void Validar_ComDadosValidos_NaoDeveTerErros()
        {
            var request = new ProcessarPagamentoRequest
            {
                PedidoId = 1
            };

            var result = _validator.TestValidate(request);

            result.ShouldNotHaveAnyValidationErrors();
        }

        [Fact]
        public void Validar_PedidoIdInvalido_DeveTerErro()
        {
            var request = new ProcessarPagamentoRequest { PedidoId = 0 };

            var result = _validator.TestValidate(request);

            result.ShouldHaveValidationErrorFor(x => x.PedidoId)
                .WithErrorMessage(string.Format(Mensagens.CampoValorMinimo, "ID do pedido", 0));
        }
    }
}
