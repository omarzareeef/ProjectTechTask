
using Application.Validation.Project;
using Domain.Entities;
using Domain.Interfaces;
using FluentValidation.Results;
using MediatR;

namespace Application.Features.Project.Commands.UpdateProject;

public class UpdateProjectCommandHandler
    (
    IRepository<ProjectEntity> repository,
    IUnitOfWork unitOfWork
    ) : IRequestHandler<UpdateProjectCommand, bool>
{
    
    public async Task<bool> Handle(UpdateProjectCommand request, CancellationToken cancellationToken)
    {
        UpdateProjectValidation validator = new UpdateProjectValidation();
        ValidationResult validationResult = validator.Validate(request.UpdateProjectDTO);
        if (!validationResult.IsValid)
        {
            return false;
        }

        var project = await repository.GetByIdAsync(request.UpdateProjectDTO.Id);
        if (project == null) return false;

        project.Name = request.UpdateProjectDTO.Name;
        project.Description = request.UpdateProjectDTO.Description;
        project.StartDate = request.UpdateProjectDTO.StartDate;
        project.EndDate = request.UpdateProjectDTO.EndDate;
        project.Status = request.UpdateProjectDTO.Status;
        project.Budget = request.UpdateProjectDTO.Budget;

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}
