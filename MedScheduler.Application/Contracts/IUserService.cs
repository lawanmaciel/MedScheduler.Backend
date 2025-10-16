using MedScheduler.Application.Dtos.Requests;
using MedScheduler.Application.Dtos.Responses;

namespace MedScheduler.Application.Contracts;

public interface IUserService
{
    Task<UserLoginResponse> UserLogin(UserLoginRequest req);
    Task CreateUser(UserCreateRequest req);
    Task<UserProfileResponse> GetUserProfile();
}