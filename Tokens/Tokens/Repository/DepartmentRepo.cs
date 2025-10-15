using Microsoft.EntityFrameworkCore;
using Tokens.Interfaces;
using Tokens.Models;

namespace Tokens.Repository
{
    public class DepartmentRepo : IDepartment
    {
        private readonly DeptDbContext _context;

        public DepartmentRepo(DeptDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Department>> GetAllDepartments()
        {
           return await _context.Departments.ToListAsync();
        }
        public async Task<Department?> GetDepartmentById(int id)
        {
            return await _context.Departments.FindAsync(id);
        }
        public async Task<Department?> GetDepartmentByName(string name)
        {
            return await _context.Departments
                        .FirstOrDefaultAsync(d => d.DeptName == name);
        }

        public async Task<Department> AddDepartment(Department department)
        {
            _context.Departments.Add(department);
            await _context.SaveChangesAsync();
            return department;
        }
        public async Task<Department?> UpdateDepartment(int id, Department department)
        {
            // Find by id (from URL)
            var existingDepartment = await _context.Departments.FindAsync(id);

            if (existingDepartment == null)
            {
                return null; // not found
            }

            // Update properties
            existingDepartment.DeptName = department.DeptName;

            await _context.SaveChangesAsync();
            return existingDepartment;
        }


        public async Task<Department> DeleteDepartment(int id)
        {
            var department = await _context.Departments.FindAsync(id);
            if (department == null)
            {
                return null;
            }
            _context.Departments.Remove(department);
            await _context.SaveChangesAsync();
            return department;
        }


     

     
       
    }
}
