using Application.DTOs.Authentication;
using Application.DTOs.Project;
using Application.Features.Authentication.Commands.Login;
using Application.Features.Authentication.Commands.RefreshAccessToken;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AccountController(IMediator mediator)
        {
            _mediator = mediator;
        }


        [HttpPost]
        public async Task<IActionResult> Login(LoginDTO loginDTO)
        {
            var command = new LoginCommand(loginDTO);
            var id = await _mediator.Send(command);
            return Ok(new { ProjectId = id });
        }

        [HttpPost]
        public async Task<IActionResult> RefreshToken(RefreshTokenDTO refreshTokenDTO)
        {
            var command = new RefreshTokenCommand(refreshTokenDTO);
            var id = await _mediator.Send(command);
            return Ok(new { ProjectId = id });
        }

    }
}
