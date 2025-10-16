namespace MedScheduler.Domain.Exceptions;

public class ScheduleNotFoundException : MedSchedulerException
{
    public ScheduleNotFoundException(long id) : base($"Agendamento com ID '{id}' não encontrado.") { }
    public ScheduleNotFoundException() : base("Agendamento não encontrado.") { }
}
