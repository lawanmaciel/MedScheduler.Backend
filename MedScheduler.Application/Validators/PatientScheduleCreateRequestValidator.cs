using FluentValidation;
using MedScheduler.Application.Dtos.Requests.Patient;

namespace MedScheduler.Application.Validators;

public class PatientScheduleCreateRequestValidator : AbstractValidator<PatientScheduleCreateRequest>
{
    public PatientScheduleCreateRequestValidator()
    {
        RuleFor(x => x.DoctorScheduleId)
            .GreaterThan(0).WithMessage("ID do agendamento deve ser maior que zero.");

        RuleFor(x => x.Notes)
            .MaximumLength(500).WithMessage("As observações devem ter no máximo 500 caracteres.")
            .When(x => !string.IsNullOrEmpty(x.Notes));
    }
}
