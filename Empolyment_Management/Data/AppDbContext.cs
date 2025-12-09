using Empolyment_Management.Entities;
using Microsoft.EntityFrameworkCore;

namespace Empolyment_Management.Data
{
    public class AppDbContext : DbContext
    {
     public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Employee> Employees => Set<Employee>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Employee>()
                        .HasIndex(e => e.Email)
                        .IsUnique();

            modelBuilder.Entity<Employee>()
            .Property(e => e.Salary)
            .HasPrecision(18, 2);  

            base.OnModelCreating(modelBuilder);

        }
    }
}
