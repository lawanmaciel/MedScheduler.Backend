namespace MedScheduler.Domain.Exceptions;

public class ScheduleConflictException : MedSchedulerException
{
    public ScheduleConflictException() : base("Conflito de horário. Já existe um agendamento neste período.") { }
    public ScheduleConflictException(DateTime startTime, DateTime endTime) 
        : base($"Conflito de horário entre {startTime:HH:mm} e {endTime:HH:mm}.") { }
}
