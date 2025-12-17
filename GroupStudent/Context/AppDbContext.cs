using GroupStudent.Models;
using Microsoft.EntityFrameworkCore;

namespace GroupStudent.Context
{
    public class AppDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=HOME-PC\\SQLEXPRESS; Database=GroupStudent; Trusted_connection=true; TrustServerCertificate=true");
            base.OnConfiguring(optionsBuilder);
        }
        public DbSet<Group> Groups { get; set; }
        public DbSet<Student> Students { get; set; }
    }
}
