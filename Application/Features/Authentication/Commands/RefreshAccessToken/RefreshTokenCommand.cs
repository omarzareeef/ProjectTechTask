using Application.DTOs.Authentication;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Authentication.Commands.RefreshAccessToken;

public record RefreshTokenCommand(RefreshTokenDTO RefreshTokenDTO) : IRequest<LoginResponseDTO>;
