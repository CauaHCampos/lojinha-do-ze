using System;
using FluentValidation;
using usuario.api.Application.DTOs.Auth;
using usuario.api.Domain.Resources;

namespace usuario.api.Application.Validators
{
    public class LoginRequestValidator : AbstractValidator<LoginRequest>
    {
        public LoginRequestValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage(string.Format(Mensagens.CampoObrigatorio, "e-mail"))
                .EmailAddress().WithMessage(string.Format(Mensagens.CampoInvalido, "e-mail"));

            RuleFor(x => x.Senha)
                .NotEmpty().WithMessage(string.Format(Mensagens.CampoObrigatorioFeminino, "senha"));
        }
    }
}
