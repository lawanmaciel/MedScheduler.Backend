using MedScheduler.Application.Dtos.Requests.Patient;
using MedScheduler.Application.Dtos.Responses.Patient;

namespace MedScheduler.Application.Contracts;

public interface IPatientScheduleService
{
    Task<List<PatientScheduleResponse>> GetPatientSchedules();
    Task<PatientScheduleResponse?> GetPatientScheduleById(long id);
    Task CreatePatientSchedule(PatientScheduleCreateRequest req);
    Task CancelPatientSchedule(long id);
}
