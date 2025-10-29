
using Application.Abstractions;
using Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Infrastructure.Services;

public class JWTService : IJWTService
{
    private readonly ILogger<JWTService> _logger;
    private readonly string _key;
    private readonly string _issuer;
    private readonly string _audience;
    private readonly int _accessTokenDurationInMinutes;
    private readonly int _refreshTokenDurationInDays;


    public JWTService(ILogger<JWTService> logger, IConfiguration configuration)
    {
        _logger = logger;

        _key = configuration["JwtSettings:Key"] ?? "YourSuperSecretKey1234567890";
        _issuer = configuration["JwtSettings:Issuer"] ?? "ProjectTechTaskAPI";
        _audience = configuration["JwtSettings:Audience"] ?? "ProjectTechTaskClient";
        _accessTokenDurationInMinutes = int.TryParse(configuration["JwtSettings:AccessTokenDurationInMinutes"], out var mins) ? mins : 15;
        _refreshTokenDurationInDays = int.TryParse(configuration["JwtSettings:RefreshTokenDurationInDays"], out var days) ? days : 2;
    }

    public string GenerateAccessToken(User user)
    {
        var claims = new List<Claim>
            {
                new Claim("Name", user.UserName),
                new Claim("NameIdentifier", user.Id.ToString()),
                new Claim("Email", user.Email ?? string.Empty),
                new Claim("Role", user.UserType?.Name ?? string.Empty)
            };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_key));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _issuer,
            audience: _audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_accessTokenDurationInMinutes),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public JwtSecurityToken GenerateRefreshToken(string userId)
    {
        List<Claim> claims = new List<Claim>
            {
                new Claim ("NameIdentifier", userId)
            };
        var key = Encoding.ASCII.GetBytes(_key);
        JwtSecurityToken tokenOptions = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.UtcNow.AddDays(Convert.ToDouble(_refreshTokenDurationInDays)),
            signingCredentials: new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256));
        return tokenOptions;
    }
}
