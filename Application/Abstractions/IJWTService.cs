
using Domain.Entities;
using System.IdentityModel.Tokens.Jwt;

namespace Application.Abstractions;

public interface IJWTService
{
    string GenerateAccessToken(User user);
    JwtSecurityToken GenerateRefreshToken(string userId);
}
