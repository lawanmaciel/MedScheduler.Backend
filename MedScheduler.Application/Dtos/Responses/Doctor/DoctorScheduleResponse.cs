namespace MedScheduler.Application.Dtos.Responses.Doctor;

public class DoctorScheduleResponse
{
    public long Id { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public bool IsAvailable { get; set; }
}