using Microsoft.EntityFrameworkCore;

namespace ApiCodeFirst.Models
{
    public class EmployeeDbContext:DbContext
    {
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<User> Users { get; set; }
        public EmployeeDbContext(DbContextOptions<EmployeeDbContext> options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Department>()
      .HasKey(d => d.DepartmentId);

            //FluentAPI
            modelBuilder.Entity<Employee>()
                .HasKey(e => e.EmployeeId);
            modelBuilder.Entity<Employee>()
                .HasOne(d=> d.Department)
                .WithMany(e => e.Employees)
                .HasForeignKey(e => e.DepartmentId);

           
            //seeding of data-HasData
            modelBuilder.Entity<Department>()
                .HasData(new Department { DepartmentId = 1, DepartmentName = "HR" },
                    new Department { DepartmentId = 2, DepartmentName = "IT" },
                    new Department { DepartmentId = 3, DepartmentName = "Finance" }
                );
            modelBuilder.Entity<Employee>()
                .HasData(
                    new Employee { EmployeeId = 1, EmployeeName = "Hadiya", DepartmentId = 1 },
                    new Employee { EmployeeId = 2, EmployeeName = "Charan", DepartmentId = 2 },
                    new Employee { EmployeeId = 3, EmployeeName = "Amber", DepartmentId = 3 }
                );
            modelBuilder.Entity<User>()
                .HasData(
                    new User { UserId = 1, Name = "Admin", Email = "admin@gmail.com", Password = "admin123" },
                    new User { UserId = 2, Name = "amber", Email = "amber@gmail.com", Password = "amber123" },
                    new User { UserId = 3, Name = "charan", Email = "charan@gmail.com", Password = "charan123" });

                    }

    }
}
