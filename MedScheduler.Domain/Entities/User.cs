using MedScheduler.Domain.Enums;

namespace MedScheduler.Domain.Entities;

public class User : BaseEntity
{
    public required string Name { get; set; }
    public required string Email { get; set; }
    public required string Password { get; set; }
    public UserType Type { get; set; }
    
    public Doctor? Doctor { get; set; }
    public Patient? Patient { get; set; }
}