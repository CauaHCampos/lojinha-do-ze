using FluentValidation;
using pedido.api.Application.DTOs.Pedido;
using pedido.api.Domain.Resources;

namespace pedido.api.Application.Validators
{
    public class CriarPedidoRequestValidator : AbstractValidator<CriarPedidoRequest>
    {
        public CriarPedidoRequestValidator()
        {
            RuleFor(x => x.UsuarioId)
                .GreaterThan(0).WithMessage(string.Format(Mensagens.CampoValorMinimo, "ID do usuário", 0));

            RuleFor(x => x.Itens)
                .NotEmpty().WithMessage(string.Format(Mensagens.CampoObrigatorioFeminino, "lista de itens"));

            RuleForEach(x => x.Itens).SetValidator(new CriarPedidoItemDtoValidator());
        }
    }

    public class CriarPedidoItemDtoValidator : AbstractValidator<CriarPedidoItemDto>
    {
        public CriarPedidoItemDtoValidator()
        {
            RuleFor(x => x.ProdutoId)
                .GreaterThan(0).WithMessage(string.Format(Mensagens.CampoValorMinimo, "ID do produto", 0));

            RuleFor(x => x.Quantidade)
                .GreaterThan(0).WithMessage(string.Format(Mensagens.CampoValorMinimo, "quantidade", 0));
        }
    }
}
