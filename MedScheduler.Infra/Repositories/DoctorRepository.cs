using MedScheduler.Domain.Entities;
using MedScheduler.Infra.Data;
using MedScheduler.Shareable.Common;
using Microsoft.EntityFrameworkCore;

namespace MedScheduler.Infra.Repositories;

public class DoctorRepository(MedSchedulerContext context)
{
    
    public async Task<long?> GetDoctorIdByUserId(long userId)
    {
        return await context.Doctors
            .Where(d => d.UserId == userId)
            .Select(d => d.Id)
            .FirstOrDefaultAsync();
    }
    
    public async Task<List<DoctorSchedule>> GetDoctorSchedules(long doctorId)
    {
        return await context.DoctorSchedules
            .Include(ds => ds.Doctor)
            .ThenInclude(d => d.User)
            .Where(x => x.DoctorId == doctorId)
            .OrderBy(x => x.StartTime)
            .ToListAsync();
    }
    
    
    public async Task<DoctorSchedule?> GetDoctorScheduleById(long id, long doctorId)
    {
        return await context.DoctorSchedules
            .Include(ds => ds.Doctor)
            .ThenInclude(d => d.User)
            .FirstOrDefaultAsync(x => x.Id == id && x.DoctorId == doctorId);
    }
    
    public async Task<DoctorSchedule?> GetDoctorScheduleById(long id)
    {
        return await context.DoctorSchedules
            .Include(ds => ds.Doctor)
            .ThenInclude(d => d.User)
            .FirstOrDefaultAsync(x => x.Id == id);
    }
    
    public async Task CreateDoctorSchedule(DoctorSchedule doctorSchedule)
    {
        await context.DoctorSchedules.AddAsync(doctorSchedule);
        await context.SaveChangesAsync();
    }
    
    public async Task UpdateDoctorSchedule(DoctorSchedule schedule)
    {
        context.DoctorSchedules.Update(schedule);
        await context.SaveChangesAsync();
    }

    public async Task DeleteDoctorSchedule(DoctorSchedule schedule)
    {
        context.DoctorSchedules.Remove(schedule);
        await context.SaveChangesAsync();
    }

    public async Task<List<DoctorSchedule>> GetAllAvailableSchedules()
    {
        var now = DateTime.UtcNow;
        return await context.DoctorSchedules
            .Include(ds => ds.Doctor)
            .ThenInclude(d => d.User)
            .Where(x => x.IsAvailable && x.StartTime > now)
            .OrderBy(x => x.StartTime)
            .ToListAsync();
    }

    public async Task<PagedResult<DoctorSchedule>> GetAvailableSchedulesPaged(PagedRequest request)
    {
        var now = DateTime.UtcNow;
        var query = context.DoctorSchedules
            .Include(ds => ds.Doctor)
            .ThenInclude(d => d.User)
            .Where(x => x.IsAvailable && x.StartTime > now)
            .OrderBy(x => x.StartTime);

        var totalCount = await query.CountAsync();
        var items = await query
            .Skip(request.Skip)
            .Take(request.Take)
            .ToListAsync();

        return new PagedResult<DoctorSchedule>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize
        };
    }
}