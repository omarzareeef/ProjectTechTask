
using Application.DTOs.Project;
using MediatR;

namespace Application.Features.Project.Commands.UpdateProject;

public record UpdateProjectCommand(UpdateProjectDTO UpdateProjectDTO)
    : IRequest<bool>;
