using Microsoft.EntityFrameworkCore;
using SimpleTaskManagment.Domain.Entities;
using System.Reflection.Emit;

namespace SimpleTaskManagment.DAL.Persistance
{
    public class AppDbContext : DbContext
    {
        public DbSet<TaskItem> Tasks { get; set; }
        public DbSet<User> Users { get; set; }
        
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
           

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(AppDbContext).Assembly);

            modelBuilder.Entity<User>().HasQueryFilter(u => !u.IsDeleted);
            base.OnModelCreating(modelBuilder);


        }

      
    }
}
