using MedScheduler.Domain.Enums;

namespace MedScheduler.Application.Dtos.Requests;

public class UserCreateRequest
{
    public required string Name { get; set; }
    public required string Email { get; set; }
    public required string Password { get; set; }
    public UserType Type { get; set; }
    
    public string? Specialty { get; set; }
    public string? Crm { get; set; }
}