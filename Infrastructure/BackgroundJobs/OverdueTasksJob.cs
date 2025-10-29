
using Application.Abstractions;
using Domain.Entities;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.BackgroundJobs;

public class OverdueTasksJob(
    IRepository<TaskEntity> repository,
    IEmailService emailService
    ) : IOverdueTasksJob
{
    public async Task OverdueTasksAsync()
    {
        var overdueTasksUsers = await repository
            .Where(t => t.DueDate < DateTime.Now.Date && t.Status != "Overdue")
            .Select(x=>x.AssignedToUser.Email).ToArrayAsync();

        if (overdueTasksUsers.Any())
        {
            await emailService.SendEmailAsync([.. overdueTasksUsers], "OverDue Task", "You have Overdue Tasks");
        }
    }
}
