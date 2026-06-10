using FluentValidation;
using produto.api.Application.DTOs.Produto;
using produto.api.Domain.Resources;

namespace produto.api.Application.Validators
{
    public class CriarProdutoRequestValidator : AbstractValidator<CriarProdutoRequest>
    {
        public CriarProdutoRequestValidator()
        {
            RuleFor(x => x.Nome)
                .NotEmpty().WithMessage(string.Format(Mensagens.CampoObrigatorio, "nome"))
                .MaximumLength(150).WithMessage(string.Format(Mensagens.CampoExcedeLimite, "nome", 150));

            RuleFor(x => x.Preco)
                .GreaterThan(0).WithMessage(string.Format(Mensagens.CampoValorMinimo, "preço", 0));

            RuleFor(x => x.QuantidadeEstoque)
                .GreaterThanOrEqualTo(0).WithMessage(string.Format(Mensagens.CampoValorMinimo, "estoque", -1));
        }
    }
}
