
using Application.DTOs.Project;
using MediatR;

namespace Application.Features.Project.Commands.CreateProject;

public record CreateProjectCommand(CreateProjectDTO CreateProjectDTO)
    : IRequest<Guid?>;
