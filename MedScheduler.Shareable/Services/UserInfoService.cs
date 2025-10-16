using System.Security.Claims;
using MedScheduler.Shareable.Contracts;
using Microsoft.AspNetCore.Http;

namespace MedScheduler.Shareable.Services;

public class UserInfo(IHttpContextAccessor httpContextAccessor) : IUserInfo
{
    public long GetLoggedUserId()
    {
        var userIdClaim = httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        
        if (string.IsNullOrEmpty(userIdClaim))
            throw new UnauthorizedAccessException("Usuário não autenticado.");
            
        if (!long.TryParse(userIdClaim, out var userId))
            throw new UnauthorizedAccessException("ID do usuário inválido.");
            
        return userId;
    }
}
