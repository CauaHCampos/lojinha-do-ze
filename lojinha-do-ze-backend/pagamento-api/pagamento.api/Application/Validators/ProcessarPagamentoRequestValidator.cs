using FluentValidation;
using pagamento.api.Application.DTOs.Pagamento;
using pagamento.api.Domain.Resources;

namespace pagamento.api.Application.Validators
{
    public class ProcessarPagamentoRequestValidator : AbstractValidator<ProcessarPagamentoRequest>
    {
        public ProcessarPagamentoRequestValidator()
        {
            RuleFor(x => x.PedidoId)
                .GreaterThan(0).WithMessage(string.Format(Mensagens.CampoValorMinimo, "ID do pedido", 0));
        }
    }
}
