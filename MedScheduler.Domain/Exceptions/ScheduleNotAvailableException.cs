namespace MedScheduler.Domain.Exceptions;

public class ScheduleNotAvailableException : MedSchedulerException
{
    public ScheduleNotAvailableException(long scheduleId) : base($"Agendamento com ID '{scheduleId}' não está mais disponível.") { }
    public ScheduleNotAvailableException() : base("Este agendamento não está mais disponível.") { }
}
