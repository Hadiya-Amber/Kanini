using ApiCodeFirst.Interfaces;
using ApiCodeFirst.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiCodeFirst.Service
{
    public class DepartmentService : IDepartment
    {
        private readonly EmployeeDbContext _context;
        public DepartmentService(EmployeeDbContext context)
        {
            _context = context;
        }
       
        public async Task<IEnumerable<Department>> GetAllDepartments()
        {
            return await _context.Departments.Include(d => d.Employees).ToListAsync();
        }
        public async Task<Department> GetDepartment(int id)
        {
            var department = await _context.Departments.FindAsync(id);
            if (department == null)
            {
                throw new KeyNotFoundException($"Department with ID {id} not found.");
            }
            return department;

        }
        public async Task<Department> AddDepartment(Department department)
        {
          _context.Departments.Add(department);
            await _context.SaveChangesAsync(); // Await SaveChangesAsync to persist changes
            return department; // Return the added Department object
        }

        public async Task<Department> DeleteDepartment(int id)
        {
            var department = await _context.Departments.FindAsync(id); // Await the ValueTask to get the Department object
            if (department == null)
            {
                throw new KeyNotFoundException($"Department with ID {id} not found.");
            }
            _context.Departments.Remove(department); // Pass the resolved Department object
            await _context.SaveChangesAsync(); // Await SaveChangesAsync to persist changes
            return department; // Return the deleted Department object
        }

        public async Task<Department> UpdateDepartment(int id, Department department)
        {

            var existingDepartment = await _context.Departments.FirstOrDefaultAsync(e => e.DepartmentId == id);

            if (existingDepartment == null)
            {
                throw new KeyNotFoundException($"Employee with ID {id} not found.");
            }

            // Update allowed fields
            existingDepartment.DepartmentName = department.DepartmentName;


            await _context.SaveChangesAsync();

            return existingDepartment;
        }
    }
    
}
