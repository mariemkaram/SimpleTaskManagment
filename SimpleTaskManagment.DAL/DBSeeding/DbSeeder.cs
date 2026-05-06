using Microsoft.EntityFrameworkCore;
using SimpleTaskManagment.DAL.Persistance;
using SimpleTaskManagment.Domain.Entities;
using SimpleTaskManagment.Domain.Enums;


namespace SimpleTaskManagment.DAL.DBSeeding
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(AppDbContext context)
        {
        
            //automatic migration
            await context.Database.MigrateAsync();


            var adminExists = await context.Users
                .IgnoreQueryFilters()
                .AnyAsync(u => u.Role == UserRole.Admin);

            if (adminExists) 
                return;

            var admin = new User
            {
                Id = Guid.NewGuid(),
                Name = "Admin",
                Email = "admin@example.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                Role = UserRole.Admin,
                IsDeleted = false,
                CreatedAt = DateTime.UtcNow
            };

            await context.Users.AddAsync(admin);
            await context.SaveChangesAsync();
        }
    }
}
