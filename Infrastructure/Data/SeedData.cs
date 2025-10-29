
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public static class SeedData
{
    public static async Task SeedAsync(ApplicationDbContext context)
    {
        await context.Database.MigrateAsync();

        if (!await context.Set<UserType>().AnyAsync())
        {
            var adminType = new UserType { Name = "Admin" };
            var managerType = new UserType { Name = "Manager" };
            var employeeType = new UserType { Name = "Employee" };

            await context.UserTypes.AddRangeAsync(adminType, managerType, employeeType);
            await context.SaveChangesAsync();
        }

        if (!await context.Users.AnyAsync(u => u.UserName == "admin"))
        {
            var adminUser = new User
            {
                UserName = "admin",
                Email = "admin@admin.com",
                Phone = "01000000000",
                Password = "1234",
                UserTypeId = 1,
                IsActive = true,
                IsDeleted = false,
                CreatedByUserId = Guid.Empty,
                Created_At = DateTime.Now
            };

            await context.Users.AddAsync(adminUser);
            await context.SaveChangesAsync();
        }
    }
}
