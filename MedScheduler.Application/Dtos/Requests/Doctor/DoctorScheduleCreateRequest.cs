namespace MedScheduler.Application.Dtos.Requests.Doctor;

public class DoctorScheduleCreateRequest
{
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
};