namespace MedScheduler.Domain.Exceptions;

public abstract class MedSchedulerException : Exception
{
    protected MedSchedulerException(string message) : base(message) { }
    protected MedSchedulerException(string message, Exception innerException) : base(message, innerException) { }
}
