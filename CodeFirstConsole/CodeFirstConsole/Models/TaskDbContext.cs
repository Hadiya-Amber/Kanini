using Microsoft.EntityFrameworkCore;

namespace CodeFirstConsole.Models;

public class TaskDbContext : DbContext
{
    public DbSet<TaskItem> Tasks { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // ✅ Change this to your local SQL Server connection string
        optionsBuilder.UseSqlServer(@"Server=LAPTOP-R68LUJKV\SQLExpress;Database=TaskTrackerDb;integrated security=true;trustservercertificate=True;");
    }
}
