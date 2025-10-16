using MedScheduler.Application.Contracts;
using MedScheduler.Application.Dtos.Requests.Doctor;
using MedScheduler.Application.Dtos.Requests.Patient;
using MedScheduler.Application.Dtos.Responses.Doctor;
using MedScheduler.Application.Dtos.Responses.Patient;
using MedScheduler.Domain.Entities;
using MedScheduler.Domain.Exceptions;
using MedScheduler.Infra.Repositories;
using MedScheduler.Shareable.Contracts;

namespace MedScheduler.Application.Services;

public class DoctorService(DoctorRepository doctorRepository, IUserInfo userInfo) : IDoctorService
{
    public async Task<List<DoctorScheduleResponse>> GetAllDoctorSchedules()
    {
        var userId = userInfo.GetLoggedUserId();
        var doctorId = await doctorRepository.GetDoctorIdByUserId(userId)
                       ?? throw new DoctorNotFoundException(userId);

        var schedules = await doctorRepository.GetDoctorSchedules(doctorId);

        return schedules.Select(s => new DoctorScheduleResponse
        {
            Id = s.Id,
            StartTime = s.StartTime,
            EndTime = s.EndTime,
            IsAvailable = s.IsAvailable
        }).ToList();
    }

    public async Task<DoctorScheduleResponse?> GetDoctorScheduleById(long id)
    {
        var userId = userInfo.GetLoggedUserId();
        var doctorId = await doctorRepository.GetDoctorIdByUserId(userId)
                       ?? throw new DoctorNotFoundException(userId);

        var schedule = await doctorRepository.GetDoctorScheduleById(id, doctorId);

        if (schedule is null) return null;

        return new DoctorScheduleResponse
        {
            Id = schedule.Id,
            StartTime = schedule.StartTime,
            EndTime = schedule.EndTime,
            IsAvailable = schedule.IsAvailable
        };
    }
    
    public async Task CreateDoctorSchedule(DoctorScheduleCreateRequest req)
    {
        var doctorId = await doctorRepository.GetDoctorIdByUserId(userInfo.GetLoggedUserId());
        if (doctorId is null || doctorId == 0) throw new DoctorNotFoundException();

        var schedule = new DoctorSchedule
        {
            DoctorId = doctorId.Value,
            StartTime = req.StartTime,
            EndTime = req.EndTime,
            IsAvailable = true
        };

        await doctorRepository.CreateDoctorSchedule(schedule);
    }
    
    public async Task UpdateDoctorSchedule(DoctorScheduleUpdateRequest req)
    {
        var userId = userInfo.GetLoggedUserId();
        var doctorId = await doctorRepository.GetDoctorIdByUserId(userId)
                       ?? throw new DoctorNotFoundException(userId);

        var schedule = await doctorRepository.GetDoctorScheduleById(req.Id, doctorId)
                       ?? throw new ScheduleNotFoundException(req.Id);

        schedule.StartTime = req.StartTime;
        schedule.EndTime = req.EndTime;
        schedule.IsAvailable = req.IsAvailable;

        await doctorRepository.UpdateDoctorSchedule(schedule);
    }

    public async Task DeleteDoctorSchedule(long id)
    {
        var userId = userInfo.GetLoggedUserId();
        var doctorId = await doctorRepository.GetDoctorIdByUserId(userId)
                       ?? throw new DoctorNotFoundException(userId);

        var schedule = await doctorRepository.GetDoctorScheduleById(id, doctorId)
                       ?? throw new ScheduleNotFoundException(id);

        await doctorRepository.DeleteDoctorSchedule(schedule);
    }

    public async Task<List<AvailableScheduleResponse>> GetAvailableSchedules()
    {
        var schedules = await doctorRepository.GetAllAvailableSchedules();

        return schedules.Select(s => new AvailableScheduleResponse
        {
            Id = s.Id,
            StartTime = s.StartTime,
            EndTime = s.EndTime,
            DoctorName = s.Doctor.User.Name,
            DoctorSpecialty = s.Doctor.Specialty,
            DoctorCrm = s.Doctor.Crm,
            IsAvailable = s.IsAvailable
        }).ToList();
    }

    public async Task BookSchedule(PatientScheduleBookRequest req)
    {
        var schedule = await doctorRepository.GetDoctorScheduleById(req.ScheduleId);
        if (schedule is null)
            throw new ScheduleNotFoundException(req.ScheduleId);

        if (!schedule.IsAvailable)
            throw new ScheduleNotAvailableException(req.ScheduleId);

        schedule.IsAvailable = false;
        await doctorRepository.UpdateDoctorSchedule(schedule);
    }
}