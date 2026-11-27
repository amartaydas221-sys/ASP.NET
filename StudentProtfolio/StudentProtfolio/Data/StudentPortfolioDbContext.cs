using Microsoft.EntityFrameworkCore;
using StudentProtfolio.Models; // <-- MAKE SURE THIS IS HERE

namespace StudentProtfolio.Data
{
    public class StudentPortfolioDbContext : DbContext
    {
        public StudentPortfolioDbContext(DbContextOptions<StudentPortfolioDbContext> options) : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<Skill> Skills { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<Message> Messages { get; set; }
    }
}