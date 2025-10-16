using MedScheduler.Application.Dtos.Responses;

namespace MedScheduler.Application.Contracts;

public interface ITokenService
{
    JwtTokenResponse Create(long id, string role);
}