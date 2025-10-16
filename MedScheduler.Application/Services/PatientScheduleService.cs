using MedScheduler.Application.Contracts;
using MedScheduler.Application.Dtos.Requests.Patient;
using MedScheduler.Application.Dtos.Responses.Patient;
using MedScheduler.Domain.Entities;
using MedScheduler.Domain.Exceptions;
using MedScheduler.Infra.Repositories;
using MedScheduler.Shareable.Contracts;

namespace MedScheduler.Application.Services;

public class PatientScheduleService(
    PatientScheduleRepository patientScheduleRepository,
    DoctorRepository doctorRepository,
    IUserInfo userInfo) : IPatientScheduleService
{
    public async Task<List<PatientScheduleResponse>> GetPatientSchedules()
    {
        var patientId = await GetPatientId();
        var schedules = await patientScheduleRepository.GetPatientSchedules(patientId);

        return schedules.Select(s => new PatientScheduleResponse
        {
            Id = s.Id,
            DoctorScheduleId = s.DoctorScheduleId,
            Notes = s.Notes,
            CreatedAt = s.CreatedAt ?? DateTime.UtcNow,
            CancelledAt = s.CancelledAt,
            IsCancelled = s.IsCancelled,
            DoctorName = s.DoctorSchedule.Doctor.User.Name,
            DoctorSpecialty = s.DoctorSchedule.Doctor.Specialty,
            DoctorCrm = s.DoctorSchedule.Doctor.Crm,
            StartTime = s.DoctorSchedule.StartTime,
            EndTime = s.DoctorSchedule.EndTime
        }).ToList();
    }

    public async Task<PatientScheduleResponse?> GetPatientScheduleById(long id)
    {
        var patientId = await GetPatientId();
        var schedule = await patientScheduleRepository.GetPatientScheduleById(id, patientId);

        if (schedule == null) return null;

        return new PatientScheduleResponse
        {
            Id = schedule.Id,
            DoctorScheduleId = schedule.DoctorScheduleId,
            Notes = schedule.Notes,
            CreatedAt = schedule.CreatedAt ?? DateTime.UtcNow,
            CancelledAt = schedule.CancelledAt,
            IsCancelled = schedule.IsCancelled,
            DoctorName = schedule.DoctorSchedule.Doctor.User.Name,
            DoctorSpecialty = schedule.DoctorSchedule.Doctor.Specialty,
            DoctorCrm = schedule.DoctorSchedule.Doctor.Crm,
            StartTime = schedule.DoctorSchedule.StartTime,
            EndTime = schedule.DoctorSchedule.EndTime
        };
    }

    public async Task CreatePatientSchedule(PatientScheduleCreateRequest req)
    {
        var patientId = await GetPatientId();

        var doctorSchedule = await doctorRepository.GetDoctorScheduleById(req.DoctorScheduleId);
        if (doctorSchedule == null)
            throw new ScheduleNotFoundException(req.DoctorScheduleId);

        if (!doctorSchedule.IsAvailable)
            throw new ScheduleNotAvailableException(req.DoctorScheduleId);

        var existingSchedule =
            await patientScheduleRepository.GetPatientScheduleByDoctorScheduleId(req.DoctorScheduleId);
        if (existingSchedule != null)
            throw new ScheduleConflictException();

        var patientSchedule = new PatientSchedule
        {
            PatientId = patientId,
            DoctorScheduleId = req.DoctorScheduleId,
            Notes = req.Notes,
            IsCancelled = false
        };

        await patientScheduleRepository.CreatePatientSchedule(patientSchedule);

        doctorSchedule.IsAvailable = false;
        await doctorRepository.UpdateDoctorSchedule(doctorSchedule);
    }

    public async Task CancelPatientSchedule(long id)
    {
        var patientId = await GetPatientId();
        
        var patientSchedule = await patientScheduleRepository.GetPatientScheduleById(id, patientId);
        if (patientSchedule == null)
            throw new ScheduleNotFoundException(id);
        
        await patientScheduleRepository.CancelPatientSchedule(id, patientId);
        
        var doctorSchedule = await doctorRepository.GetDoctorScheduleById(patientSchedule.DoctorScheduleId);
        if (doctorSchedule != null)
        {
            doctorSchedule.IsAvailable = true;
            await doctorRepository.UpdateDoctorSchedule(doctorSchedule);
        }
    }

    private async Task<long> GetPatientId()
    {
        var userId = userInfo.GetLoggedUserId();
        var patientId = await patientScheduleRepository.GetPatientIdByUserId(userId);
        if (patientId == null || patientId == 0)
            throw new UserNotFoundException(userId);
        return patientId.Value;
    }
}