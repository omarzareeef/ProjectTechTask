
using Domain.Entities;
using Domain.Interfaces;
using MediatR;

namespace Application.Features.Project.Commands.CreateProject;

public class CreateProjectCommandHandler
    (
    IRepository<ProjectEntity> repository,
    IUnitOfWork unitOfWork
    ) : IRequestHandler<CreateProjectCommand, Guid>
{
    public async Task<Guid> Handle(CreateProjectCommand request, CancellationToken cancellationToken)
    {
        var project = new ProjectEntity
        {
            Name = request.CreateProjectDTO.Name,
            Description = request.CreateProjectDTO.Description,
            StartDate = request.CreateProjectDTO.StartDate,
            EndDate = request.CreateProjectDTO.EndDate,
            Status = request.CreateProjectDTO.Status,
            Budget = request.CreateProjectDTO.Budget
        };

        repository.AddAsync(project);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return project.Id;
    }
}
