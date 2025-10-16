using MedScheduler.Domain.Enums;

namespace MedScheduler.Application.Dtos.Responses;

public class UserProfileResponse
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public UserType Type { get; set; }
    public DateTime CreatedAt { get; set; }
    
    public string? Specialty { get; set; }
    public string? Crm { get; set; }
}
