using Microsoft.EntityFrameworkCore;
using TaskManager.Models;

namespace TaskManager.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Tasktbl> Tasktbl { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Tasktbl>().ToTable("Tasktbl");

            modelBuilder.Entity<Tasktbl>().HasData(
                    new Tasktbl
                    {
                        Id = 1,
                        Title = "Database Setup",
                        Description = "Configure database and connection strings",
                        IsComplete = false

                    },
                new Tasktbl
                {
                    Id = 2,
                    Title = "UI Design",
                    Description = "Build frontend layout for the dashboard",
                    IsComplete = false
                },
                new Tasktbl
                {
                    Id = 3,
                    Title = "Backend Logic",
                    Description = "Implement API endpoints and business logic",
                    IsComplete = false

                },
                new Tasktbl
                {
                    Id = 4,
                    Title = "API Testing",
                    Description = "Test API endpoints with Postman",
                    IsComplete = false

                },
                new Tasktbl
                {
                    Id = 5,
                    Title = "Authentication Setup",
                    Description = "Implement login, registration, and role-based access",
                    IsComplete = false
                },
                 new Tasktbl
                 {
                     Id = 6,
                     Title = "Error Handling",
                     Description = "Add proper error handling and logging",
                     IsComplete = false
                 },
    new Tasktbl
    {
        Id = 7,
        Title = "Frontend Integration",
        Description = "Connect frontend with backend API endpoints",
        IsComplete = false
    },
    new Tasktbl
    {
        Id = 8,
        Title = "Deployment",
        Description = "Deploy the application to a server",
        IsComplete = false
    },
    new Tasktbl
    {
        Id = 9,
        Title = "Unit Testing",
        Description = "Write unit tests for critical functions",
        IsComplete = false
    },
    new Tasktbl
    {
        Id = 10,
        Title = "Documentation",
        Description = "Write project documentation and README",
        IsComplete = false
    }


                );
        }
    }
}