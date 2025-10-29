using Application.DTOs.Task;
using Application.Features.Task.Commands.BulkUpdateStatus;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TasksController : ControllerBase
    {
        private readonly IMediator _mediator;

        public TasksController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPut("StatusBulkUpdate"), ProducesResponseType(typeof(bool), 200)]
        public async Task<IActionResult> StatusBulkUpdate(BulkUpdateStatusDTO bulkUpdateStatusDTO)
        {
            var command = new BulkUpdateStatusCommand(bulkUpdateStatusDTO);
            var result = await _mediator.Send(command);
            return result ? Ok() : NotFound();
        }
    }
}
