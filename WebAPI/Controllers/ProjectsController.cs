using Application.DTOs.Project;
using Application.Features.Project.Commands.CreateProject;
using Application.Features.Project.Commands.DeleteProject;
using Application.Features.Project.Commands.UpdateProject;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProjectsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ProjectsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateProjectDTO createProjectDTO)
        {
            var command = new CreateProjectCommand(createProjectDTO);
            var id = await _mediator.Send(command);
            return id.HasValue ? Ok(new { ProjectId = id }) : ValidationProblem();
        }

        //[HttpGet]
        //public async Task<IActionResult> GetAll()
        //{
        //    var projects = await _mediator.Send(new GetAllProjectsQuery());
        //    return Ok(projects);
        //}

        [HttpPut]
        public async Task<IActionResult> Update(UpdateProjectDTO updateProjectDTO)
        {
            var command = new UpdateProjectCommand(updateProjectDTO);
            var result = await _mediator.Send(command);
            return result ? Ok() : NotFound();
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(Guid id)
        {
            var success = await _mediator.Send(new DeleteProjectCommand(id));
            return success ? Ok() : NotFound();
        }
    }
}
