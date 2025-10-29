using Application.Abstractions;
using Application.DTOs.Authentication;
using Domain.Entities;
using Domain.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.IdentityModel.Tokens.Jwt;

namespace Application.Features.Authentication.Commands.Login;


public class LoginCommandHandler
    (
    IRepository<User> repository,
    IUnitOfWork unitOfWork,
    IJWTService jwtService,
    IConfiguration configuration
    ) : IRequestHandler<LoginCommand, LoginResponseDTO>
{

    public async Task<LoginResponseDTO> Handle(LoginCommand request, CancellationToken cancellationToken)
    {

        User? user = await repository.Where(x => x.UserName.Trim().ToLower() == request.LoginDTO.UserName.Trim().ToLower()).FirstOrDefaultAsync();
        if (user == null)
            return new LoginResponseDTO();
        if (user.IsActive || user.IsDeleted)
            return new LoginResponseDTO();
        if (!user.IsActivated)
            return new LoginResponseDTO();

        PasswordHasher<User> passwordHasher = new PasswordHasher<User>();
        PasswordVerificationResult passwordCheck = passwordHasher.VerifyHashedPassword(user, user.Password, request.LoginDTO.Password);
        if (passwordCheck == PasswordVerificationResult.Failed)
            return new LoginResponseDTO();

        string sessionId = Guid.NewGuid().ToString();

        var accessToken = jwtService.GenerateAccessToken(user);
        var refreshToken = jwtService.GenerateRefreshToken(user.Id.ToString());

        user.RefreshTokens.Add(new RefreshToken
        {
            CreatedOn = DateTime.Now,
            ExpiresOn = refreshToken.ValidTo,
            Token = new JwtSecurityTokenHandler().WriteToken(refreshToken),
            UserId = user.Id,
            SessionId = sessionId
        });

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return new LoginResponseDTO { AccessToken = accessToken};
    }
}
