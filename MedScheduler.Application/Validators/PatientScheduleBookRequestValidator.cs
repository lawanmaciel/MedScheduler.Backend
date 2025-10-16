using FluentValidation;
using MedScheduler.Application.Dtos.Requests.Patient;

namespace MedScheduler.Application.Validators;

public class PatientScheduleBookRequestValidator : AbstractValidator<PatientScheduleBookRequest>
{
    public PatientScheduleBookRequestValidator()
    {
        RuleFor(x => x.ScheduleId)
            .GreaterThan(0).WithMessage("ID do agendamento deve ser maior que zero.");
    }
}
