namespace MedScheduler.Application.Dtos.Responses.Patient;

public class AvailableScheduleResponse
{
    public long Id { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public string DoctorName { get; set; } = string.Empty;
    public string DoctorSpecialty { get; set; } = string.Empty;
    public string DoctorCrm { get; set; } = string.Empty;
    public bool IsAvailable { get; set; }
}
