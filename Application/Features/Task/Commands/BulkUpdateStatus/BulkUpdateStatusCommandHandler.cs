
using Domain.Entities;
using Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Task.Commands.BulkUpdateStatus;


public class BulkUpdateStatusCommandHandler
    (
    IRepository<TaskEntity> repository,
    IUnitOfWork unitOfWork
    ) : IRequestHandler<BulkUpdateStatusCommand, bool>
{

    public async Task<bool> Handle(BulkUpdateStatusCommand request, CancellationToken cancellationToken)
    {
        var tasks = await repository.ExecuteUpdateAsync(
            x => x.ProjectId == request.BulkUpdateStatusDTO.ProjectId,
            x => x.SetProperty(
                b => b.Status,
                request.BulkUpdateStatusDTO.Status)
            );
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}