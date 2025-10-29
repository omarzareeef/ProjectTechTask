
using Domain.Entities;
using Domain.Interfaces;
using MediatR;

namespace Application.Features.Project.Commands.DeleteProject;

public class DeleteProjectCommandHandler
    (
    IRepository<ProjectEntity> repository,
    IUnitOfWork unitOfWork
    ) : IRequestHandler<DeleteProjectCommand, bool>
{
    public async Task<bool> Handle(DeleteProjectCommand request, CancellationToken cancellationToken)
    {
        var project = await repository.GetByIdAsync(request.Id);
        if (project == null) return false;

        repository.Delete(project);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}
