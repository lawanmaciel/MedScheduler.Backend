namespace MedScheduler.Application.Dtos.Requests.Patient;

public class PatientScheduleBookRequest
{
    public long ScheduleId { get; set; }
    public long PatientId { get; set; }
    public string? Notes { get; set; }
}
