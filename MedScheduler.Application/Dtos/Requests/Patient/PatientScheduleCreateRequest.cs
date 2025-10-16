namespace MedScheduler.Application.Dtos.Requests.Patient;

public class PatientScheduleCreateRequest
{
    public long DoctorScheduleId { get; set; }
    public string? Notes { get; set; }
}
