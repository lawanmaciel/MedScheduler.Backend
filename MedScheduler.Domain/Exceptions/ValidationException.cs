namespace MedScheduler.Domain.Exceptions;

public class ValidationException : MedSchedulerException
{
    public Dictionary<string, string[]> Errors { get; }

    public ValidationException() : base("Erro de validação.")
    {
        Errors = new Dictionary<string, string[]>();
    }

    public ValidationException(Dictionary<string, string[]> errors) : base("Erro de validação.")
    {
        Errors = errors;
    }

    public ValidationException(string message) : base(message)
    {
        Errors = new Dictionary<string, string[]>();
    }
}
