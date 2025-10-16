using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using MedScheduler.Application.Contracts;
using MedScheduler.Application.Dtos.Responses;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace MedScheduler.Application.Services;

public class TokenService(IConfiguration config) : ITokenService
{
    public JwtTokenResponse Create(long id, string role)
    {
        var key = Encoding.ASCII.GetBytes(config["Auth:Key"]!);
        var issuer = config["Auth:Issuer"] ?? "MedScheduler";
        var audience = config["Auth:Audience"] ?? "MedScheduler-Users";

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, id.ToString()),
            new(ClaimTypes.Role, role),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(JwtRegisteredClaimNames.Iat, new DateTimeOffset(DateTime.UtcNow).ToUnixTimeSeconds().ToString(), ClaimValueTypes.Integer64)
        };
        
        var tokenConfig = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddHours(3),
            Issuer = issuer,
            Audience = audience,
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        var token = tokenHandler.CreateToken(tokenConfig);
        var tokenString = tokenHandler.WriteToken(token);

        return new JwtTokenResponse(tokenString);
    }
}