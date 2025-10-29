using Application.Abstractions;
using FluentValidation;
using Hangfire;
using Microsoft.Extensions.DependencyInjection;

namespace Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            var assembly = typeof(DependencyInjection).Assembly;

            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(assembly));

            services.AddValidatorsFromAssembly(assembly);

            RecurringJob.AddOrUpdate<IOverdueTasksJob>(
                "overdue-tasks",
                job => job.OverdueTasksAsync(),
                Cron.Daily
            );

            return services;
        }
    }
}
