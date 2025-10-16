using FluentValidation;
using MedScheduler.Application.Dtos.Requests.Doctor;

namespace MedScheduler.Application.Validators;

public class DoctorScheduleUpdateRequestValidator : AbstractValidator<DoctorScheduleUpdateRequest>
{
    public DoctorScheduleUpdateRequestValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("ID do agendamento deve ser maior que zero.");

        RuleFor(x => x.StartTime)
            .NotEmpty().WithMessage("A data/hora de início é obrigatória.");

        RuleFor(x => x.EndTime)
            .NotEmpty().WithMessage("A data/hora de fim é obrigatória.")
            .GreaterThan(x => x.StartTime).WithMessage("A data/hora de fim deve ser posterior ao início.");

        RuleFor(x => x)
            .Must(HaveValidDuration).WithMessage("A duração do agendamento deve ser entre 15 minutos e 8 horas.");
    }

    private static bool HaveValidDuration(DoctorScheduleUpdateRequest request)
    {
        var duration = request.EndTime - request.StartTime;
        return duration.TotalMinutes >= 15 && duration.TotalHours <= 8;
    }
}
