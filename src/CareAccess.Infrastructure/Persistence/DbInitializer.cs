using CareAccess.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CareAccess.Infrastructure.Persistence;

public static class DbInitializer
{
    public static async Task SeedAsync(AppDbContext context)
    {
        if (!await context.Roles.AnyAsync())
        {
            var superAdminRole = new Role { Id = Guid.NewGuid(), Name = "Super Admin" };
            var adminRole = new Role { Id = Guid.NewGuid(), Name = "Admin" };
            var doctorRole = new Role { Id = Guid.NewGuid(), Name = "Doctor" };
            var nurseRole = new Role { Id = Guid.NewGuid(), Name = "Nurse" };

            context.Roles.AddRange(superAdminRole, adminRole, doctorRole, nurseRole);

            var adminUser = new User
            {
                Id = Guid.NewGuid(),
                Name = "Admin User",
                Email = "admin@careaccess.com",
                PasswordHash = "Admin@123", // In a real app, this should be hashed
                RoleId = superAdminRole.Id
            };

            context.Users.Add(adminUser);

            await context.SaveChangesAsync();
        }
    }
}
