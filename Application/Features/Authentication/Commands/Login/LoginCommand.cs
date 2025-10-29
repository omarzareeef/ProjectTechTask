using Application.DTOs.Authentication;
using MediatR;

namespace Application.Features.Authentication.Commands.Login;

public record LoginCommand(LoginDTO LoginDTO) : IRequest<LoginResponseDTO>;
