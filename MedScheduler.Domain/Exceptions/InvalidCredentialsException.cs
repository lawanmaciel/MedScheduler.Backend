namespace MedScheduler.Domain.Exceptions;

public class InvalidCredentialsException : MedSchedulerException
{
    public InvalidCredentialsException() : base("Credenciais inválidas. Email ou senha incorretos.") { }
}
