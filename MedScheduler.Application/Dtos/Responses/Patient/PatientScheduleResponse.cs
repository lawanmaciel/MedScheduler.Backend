namespace MedScheduler.Application.Dtos.Responses.Patient;

public class PatientScheduleResponse
{
    public long Id { get; set; }
    public long DoctorScheduleId { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? CancelledAt { get; set; }
    public bool IsCancelled { get; set; }
    
    public string DoctorName { get; set; } = string.Empty;
    public string DoctorSpecialty { get; set; } = string.Empty;
    public string DoctorCrm { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
}
