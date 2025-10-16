namespace MedScheduler.Domain.Entities;

public class Doctor : BaseEntity
{
    public long UserId { get; set; }
    public required string Specialty { get; set; }
    public required string Crm { get; set; }
    
    public User User { get; set; }
    public ICollection<DoctorSchedule> Schedules { get; set; }
}
