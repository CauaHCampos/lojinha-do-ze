using System;
using FluentValidation;
using usuario.api.Application.DTOs.Auth;
using usuario.api.Domain.Resources;

namespace usuario.api.Application.Validators
{
    public class RegistrarUsuarioRequestValidator : AbstractValidator<RegistrarUsuarioRequest>
    {
        public RegistrarUsuarioRequestValidator()
        {
            RuleFor(x => x.Nome)
                .NotEmpty().WithMessage(string.Format(Mensagens.CampoObrigatorio, "nome"))
                .MaximumLength(100).WithMessage(string.Format(Mensagens.CampoExcedeLimite, "nome", 100));

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage(string.Format(Mensagens.CampoObrigatorio, "e-mail"))
                .EmailAddress().WithMessage(string.Format(Mensagens.CampoInvalido, "e-mail"))
                .MaximumLength(150).WithMessage(string.Format(Mensagens.CampoExcedeLimite, "e-mail", 150));

            RuleFor(x => x.Senha)
                .NotEmpty().WithMessage(string.Format(Mensagens.CampoObrigatorioFeminino, "senha"))
                .MinimumLength(6).WithMessage(string.Format(Mensagens.CampoMinimoCaracteres, "senha", 6))
                .MaximumLength(100).WithMessage(string.Format(Mensagens.CampoExcedeLimite, "senha", 100));
        }
    }
}
