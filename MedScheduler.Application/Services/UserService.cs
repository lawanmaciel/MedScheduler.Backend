using MedScheduler.Application.Contracts;
using MedScheduler.Application.Dtos.Requests;
using MedScheduler.Application.Dtos.Responses;
using MedScheduler.Domain.Entities;
using MedScheduler.Domain.Enums;
using MedScheduler.Domain.Exceptions;
using MedScheduler.Infra.Repositories;
using MedScheduler.Shareable.Contracts;

namespace MedScheduler.Application.Services;

public class UserService(
    UserRepository userRepository,
    ITokenService tokenService,
    IPasswordManager passwordManager,
    IUserInfo userInfo) : IUserService
{
    public async Task<UserLoginResponse> UserLogin(UserLoginRequest req)
    {
        var user = await userRepository.GetUserByEmail(req.Email);

        if (user == null)
        {
            throw new UserNotFoundException(req.Email);
        }

        var validPassword = passwordManager.DecryptPassword(user.Password, req.Password);

        if (!validPassword)
        {
            throw new InvalidCredentialsException();
        }

        var token = tokenService.Create(user.Id, user.Type.ToString());

        return new UserLoginResponse(user.Id, user.Name, user.Email, user.Type, token.Token);
    }

    public async Task CreateUser(UserCreateRequest req)
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(req.Name))
            errors.Add("Name", new[] { "O nome é obrigatório." });

        if (string.IsNullOrWhiteSpace(req.Email))
            errors.Add("Email", new[] { "O e-mail é obrigatório." });

        if (string.IsNullOrWhiteSpace(req.Password))
            errors.Add("Password", new[] { "A senha é obrigatória." });

        if (!Enum.IsDefined(typeof(UserType), req.Type))
            errors.Add("Type", new[] { "Tipo de usuário inválido." });

        if (errors.Any())
        {
            throw new ValidationException(errors);
        }

        var user = new User
        {
            Name = req.Name.Trim(),
            Email = req.Email.Trim().ToLower(),
            Password = passwordManager.EncryptPassword(req.Password),
            Type = req.Type
        };

        switch (req.Type)
        {
            case UserType.Doctor:
                if (string.IsNullOrWhiteSpace(req.Specialty) || string.IsNullOrWhiteSpace(req.Crm))
                    throw new ValidationException("Os campos 'Specialty' e 'Crm' são obrigatórios para médicos.");

                user.Doctor = new Doctor
                {
                    Specialty = req.Specialty!,
                    Crm = req.Crm!
                };
                break;

            case UserType.Patient:
                user.Patient = new Patient();
                break;

            default:
                throw new ValidationException("Tipo de usuário não suportado.");
        }

        await userRepository.CreateUser(user);
    }

    public async Task<UserProfileResponse> GetUserProfile()
    {
        var userId = userInfo.GetLoggedUserId();
        
        var user = await userRepository.GetUserById(userId);
        if (user == null)
        {
            throw new UserNotFoundException(userId.ToString());
        }

        var response = new UserProfileResponse
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            Type = user.Type,
            CreatedAt = user.CreatedAt ?? DateTime.UtcNow
        };

        if (user.Type == UserType.Doctor && user.Doctor != null)
        {
            response.Specialty = user.Doctor.Specialty;
            response.Crm = user.Doctor.Crm;
        }

        return response;
    }

}