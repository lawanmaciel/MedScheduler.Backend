using MedScheduler.Domain.Enums;

namespace MedScheduler.Application.Dtos.Responses;

public record UserLoginResponse(
    long Id,
    string Name,
    string Email,
    UserType Type,
    string Token
);