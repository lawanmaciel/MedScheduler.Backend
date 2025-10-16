namespace MedScheduler.Application.Dtos.Responses;

public class JwtTokenResponse(string token)
{
    public string Token { get; } = token;
}