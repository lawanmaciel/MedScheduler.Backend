using MedScheduler.Application.Dtos.Requests.Doctor;
using MedScheduler.Application.Dtos.Requests.Patient;
using MedScheduler.Application.Dtos.Responses.Doctor;
using MedScheduler.Application.Dtos.Responses.Patient;

namespace MedScheduler.Application.Contracts;

public interface IDoctorService
{
    Task<List<DoctorScheduleResponse>> GetAllDoctorSchedules();
    Task<DoctorScheduleResponse?> GetDoctorScheduleById(long id);
    Task CreateDoctorSchedule(DoctorScheduleCreateRequest req);
    Task UpdateDoctorSchedule(DoctorScheduleUpdateRequest req);
    Task DeleteDoctorSchedule(long id);
    
    Task<List<AvailableScheduleResponse>> GetAvailableSchedules();
    Task BookSchedule(PatientScheduleBookRequest req);
}