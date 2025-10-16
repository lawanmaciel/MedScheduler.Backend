namespace MedScheduler.Domain.Entities;

public class DoctorSchedule : BaseEntity
{
    public long DoctorId { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public bool IsAvailable { get; set; } = true;

    public Doctor Doctor { get; set; }
}