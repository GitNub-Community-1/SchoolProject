using Microsoft.EntityFrameworkCore;
using TestExam.Api.Models;

namespace TestExam.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Exam> Exams { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Exam>().HasKey(e => e.Id);

            // seed sample data
            modelBuilder.Entity<Exam>().HasData(
                new Exam { Id = 1, Title = "Mathematics Final", Description = "Final exam for math.", Date = DateTime.UtcNow.AddDays(7), MaxScore = 100 },
                new Exam { Id = 2, Title = "Physics Midterm", Description = "Midterm physics exam.", Date = DateTime.UtcNow.AddDays(14), MaxScore = 100 }
            );
        }
    }
}
