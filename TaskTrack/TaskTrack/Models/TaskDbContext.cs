using Microsoft.EntityFrameworkCore;

namespace TaskTrack.Models
{
    public class TaskDbContext : DbContext
    {
        // ✅ Required for EF Core DI (used in Program.cs)
        public TaskDbContext(DbContextOptions<TaskDbContext> options)
            : base(options)
        {
        }

        // ✅ Optional: only if you use OnConfiguring as fallback
        public TaskDbContext() { }

        public DbSet<TaskItem> TaskItems { get; set; }

        // Optional fallback
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("data source=LAPTOP-R68LUJKV\\SQLExpress;database=KaniniTrainingDB;integrated security=true;trustservercertificate=True;");
            }
        }
    }
}
