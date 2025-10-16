namespace MedScheduler.Domain.Entities;

public class PatientSchedule : BaseEntity
{
    public long PatientId { get; set; }
    public long DoctorScheduleId { get; set; }
    public string? Notes { get; set; }
    public DateTime? CancelledAt { get; set; }
    public bool IsCancelled { get; set; }
    
    public Patient Patient { get; set; } = null!;
    public DoctorSchedule DoctorSchedule { get; set; } = null!;
}
