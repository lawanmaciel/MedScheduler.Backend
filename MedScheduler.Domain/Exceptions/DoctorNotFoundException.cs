namespace MedScheduler.Domain.Exceptions;

public class DoctorNotFoundException : MedSchedulerException
{
    public DoctorNotFoundException(long userId) : base($"Médico não encontrado para o usuário com ID '{userId}'.") { }
    public DoctorNotFoundException() : base("Médico não encontrado.") { }
}
