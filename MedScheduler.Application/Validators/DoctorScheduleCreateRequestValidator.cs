using FluentValidation;
using MedScheduler.Application.Dtos.Requests.Doctor;

namespace MedScheduler.Application.Validators;

public class DoctorScheduleCreateRequestValidator : AbstractValidator<DoctorScheduleCreateRequest>
{
    public DoctorScheduleCreateRequestValidator()
    {
        RuleFor(x => x.StartTime)
            .NotEmpty().WithMessage("A data/hora de início é obrigatória.")
            .Must(BeInTheFuture).WithMessage("A data/hora de início deve ser no futuro.");

        RuleFor(x => x.EndTime)
            .NotEmpty().WithMessage("A data/hora de fim é obrigatória.")
            .Must(BeInTheFuture).WithMessage("A data/hora de fim deve ser no futuro.")
            .GreaterThan(x => x.StartTime).WithMessage("A data/hora de fim deve ser posterior ao início.");

        RuleFor(x => x)
            .Must(HaveValidDuration).WithMessage("A duração do agendamento deve ser entre 15 minutos e 8 horas.");
    }

    private static bool BeInTheFuture(DateTime dateTime)
    {
        return dateTime > DateTime.UtcNow;
    }

    private static bool HaveValidDuration(DoctorScheduleCreateRequest request)
    {
        var duration = request.EndTime - request.StartTime;
        return duration.TotalMinutes >= 15 && duration.TotalHours <= 8;
    }
}
