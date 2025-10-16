namespace MedScheduler.Domain.Exceptions;

public class UserNotFoundException : MedSchedulerException
{
    public UserNotFoundException(string email) : base($"Usuário com email '{email}' não encontrado.") { }
    public UserNotFoundException(long id) : base($"Usuário com ID '{id}' não encontrado.") { }
}
