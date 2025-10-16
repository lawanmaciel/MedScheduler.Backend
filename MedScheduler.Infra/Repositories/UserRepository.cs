using MedScheduler.Domain.Entities;
using MedScheduler.Domain.Exceptions;
using MedScheduler.Infra.Data;
using Microsoft.EntityFrameworkCore;

namespace MedScheduler.Infra.Repositories;

public class UserRepository(MedSchedulerContext context)
{
    public async Task<User?> GetUserByEmail(string email)
    {
        return await context.Users
            .FirstOrDefaultAsync(u => u.Email == email);
    }
    
    public async Task<User?> GetUserById(long id)
    {
        return await context.Users
            .Include(u => u.Doctor)
            .Include(u => u.Patient)
            .FirstOrDefaultAsync(u => u.Id == id);
    }
    
    public async Task CreateUser(User user)
    {
        var existingUser = await context.Users.FirstOrDefaultAsync(u => u.Email == user.Email);
        if (existingUser != null)
            throw new ValidationException("Já existe um usuário cadastrado com este email.");
        
        await context.Users.AddAsync(user);
        await context.SaveChangesAsync();
    }
}