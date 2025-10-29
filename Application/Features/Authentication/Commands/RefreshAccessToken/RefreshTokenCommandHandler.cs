
using Application.Abstractions;
using Application.DTOs.Authentication;
using Domain.Entities;
using Domain.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.IdentityModel.Tokens.Jwt;

namespace Application.Features.Authentication.Commands.RefreshAccessToken;

public class RefreshTokenCommandHandler
    (
    IRepository<User> userRepository,
    IRepository<RefreshToken> refreshTokenRepository,
    IUnitOfWork unitOfWork,
    IJWTService jwtService,
    IConfiguration configuration
    ) : IRequestHandler<RefreshTokenCommand, LoginResponseDTO>
{

    public async Task<LoginResponseDTO> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        RefreshToken? refreshTokenEntity = refreshTokenRepository.Where(x => x.Token == request.RefreshTokenDTO.RefreshToken).FirstOrDefault();

        if (refreshTokenEntity is null || refreshTokenEntity.ExpiresOn < DateTime.UtcNow)
        {
            return new LoginResponseDTO();
        }

        var user = refreshTokenEntity.User;
        LoginResponseDTO loginResult = new();
        string sessionId = Guid.NewGuid().ToString();

        var accessToken = jwtService.GenerateAccessToken(user);
        var refreshToken = jwtService.GenerateRefreshToken(user.Id.ToString());

        refreshTokenEntity.Token = new JwtSecurityTokenHandler().WriteToken(refreshToken);
        refreshTokenEntity.ExpiresOn = DateTime.UtcNow.AddDays(int.TryParse(configuration["JwtSettings:RefreshTokenDurationInDays"], out var days) ? days : 2);
        refreshTokenEntity.SessionId = sessionId;
        
        await unitOfWork.SaveChangesAsync(cancellationToken);

        loginResult.AccessToken = accessToken;

        return loginResult;
    }
}
