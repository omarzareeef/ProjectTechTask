
using Application.DTOs.Task;
using MediatR;

namespace Application.Features.Task.Commands.BulkUpdateStatus;

public record BulkUpdateStatusCommand(BulkUpdateStatusDTO BulkUpdateStatusDTO) : IRequest<bool>;
