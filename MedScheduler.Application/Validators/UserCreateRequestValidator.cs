using FluentValidation;
using MedScheduler.Application.Dtos.Requests;
using MedScheduler.Domain.Enums;

namespace MedScheduler.Application.Validators;

public class UserCreateRequestValidator : AbstractValidator<UserCreateRequest>
{
    public UserCreateRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("O nome é obrigatório.")
            .Length(2, 100).WithMessage("O nome deve ter entre 2 e 100 caracteres.")
            .Matches(@"^[a-zA-ZÀ-ÿ\s]+$").WithMessage("O nome deve conter apenas letras e espaços.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("O email é obrigatório.")
            .EmailAddress().WithMessage("Formato de email inválido.")
            .MaximumLength(100).WithMessage("O email deve ter no máximo 100 caracteres.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("A senha é obrigatória.")
            .MinimumLength(8).WithMessage("A senha deve ter pelo menos 8 caracteres.")
            .Matches(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]+$")
            .WithMessage("A senha deve conter pelo menos: 1 letra minúscula, 1 letra maiúscula, 1 número e 1 caractere especial.");

        RuleFor(x => x.Type)
            .IsInEnum().WithMessage("Tipo de usuário inválido.");

        When(x => x.Type == UserType.Doctor, () =>
        {
            RuleFor(x => x.Specialty)
                .NotEmpty().WithMessage("A especialidade é obrigatória para médicos.")
                .MaximumLength(100).WithMessage("A especialidade deve ter no máximo 100 caracteres.");

            RuleFor(x => x.Crm)
                .NotEmpty().WithMessage("O CRM é obrigatório para médicos.")
                .Matches(@"^\d{4,6}$").WithMessage("O CRM deve conter entre 4 e 6 dígitos.");
        });
    }
}
