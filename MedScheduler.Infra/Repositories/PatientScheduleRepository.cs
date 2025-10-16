using MedScheduler.Domain.Entities;
using MedScheduler.Infra.Data;
using MedScheduler.Shareable.Common;
using Microsoft.EntityFrameworkCore;

namespace MedScheduler.Infra.Repositories;

public class PatientScheduleRepository(MedSchedulerContext context)
{
    public async Task<long?> GetPatientIdByUserId(long userId)
    {
        return await context.Patients
            .Where(p => p.UserId == userId)
            .Select(p => p.Id)
            .FirstOrDefaultAsync();
    }
    public async Task<PatientSchedule?> GetPatientScheduleById(long id, long patientId)
    {
        return await context.PatientSchedules
            .Include(ps => ps.DoctorSchedule)
            .ThenInclude(ds => ds.Doctor)
            .ThenInclude(d => d.User)
            .FirstOrDefaultAsync(ps => ps.Id == id && ps.PatientId == patientId);
    }

    public async Task<List<PatientSchedule>> GetPatientSchedules(long patientId)
    {
        return await context.PatientSchedules
            .Include(ps => ps.DoctorSchedule)
            .ThenInclude(ds => ds.Doctor)
            .ThenInclude(d => d.User)
            .Where(ps => ps.PatientId == patientId && !ps.IsCancelled)
            .OrderBy(ps => ps.DoctorSchedule.StartTime)
            .ToListAsync();
    }

    public async Task<PatientSchedule?> GetPatientScheduleByDoctorScheduleId(long doctorScheduleId)
    {
        return await context.PatientSchedules
            .FirstOrDefaultAsync(ps => ps.DoctorScheduleId == doctorScheduleId && !ps.IsCancelled);
    }

    public async Task CreatePatientSchedule(PatientSchedule patientSchedule)
    {
        await context.PatientSchedules.AddAsync(patientSchedule);
        await context.SaveChangesAsync();
    }

    public async Task UpdatePatientSchedule(PatientSchedule patientSchedule)
    {
        context.PatientSchedules.Update(patientSchedule);
        await context.SaveChangesAsync();
    }

    public async Task CancelPatientSchedule(long id, long patientId)
    {
        var patientSchedule = await context.PatientSchedules
            .FirstOrDefaultAsync(ps => ps.Id == id && ps.PatientId == patientId);

        if (patientSchedule != null)
        {
            patientSchedule.IsCancelled = true;
            patientSchedule.CancelledAt = DateTime.UtcNow;
            await context.SaveChangesAsync();
        }
    }

    public async Task<PagedResult<PatientSchedule>> GetPatientSchedulesPaged(long patientId, PagedRequest request)
    {
        var query = context.PatientSchedules
            .Include(ps => ps.DoctorSchedule)
            .ThenInclude(ds => ds.Doctor)
            .ThenInclude(d => d.User)
            .Where(ps => ps.PatientId == patientId && !ps.IsCancelled)
            .OrderBy(ps => ps.DoctorSchedule.StartTime);

        var totalCount = await query.CountAsync();
        var items = await query
            .Skip(request.Skip)
            .Take(request.Take)
            .ToListAsync();

        return new PagedResult<PatientSchedule>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize
        };
    }
}
