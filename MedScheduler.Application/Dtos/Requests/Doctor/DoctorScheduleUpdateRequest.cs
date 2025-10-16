namespace MedScheduler.Application.Dtos.Requests.Doctor;

public class DoctorScheduleUpdateRequest
{
    public long Id { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public bool IsAvailable { get; set; }
}