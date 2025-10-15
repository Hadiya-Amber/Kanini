using ApiCodeFirst.Interfaces;
using ApiCodeFirst.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiCodeFirst.Service
{
    public class EmployeeService : IEmployee
    {
        private readonly EmployeeDbContext _context;

        public EmployeeService(EmployeeDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Employee>> GetAllEmployees()
        {
            return await _context.Employees.Include(e => e.Department).ToListAsync();
        }
        public async Task<Employee> GetEmployee(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null)
            {
                throw new KeyNotFoundException($"Employee with ID {id} not found.");
            }
            return employee;

        }

        public async Task<Employee> AddEmployee(Employee employee)
        {
            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();
            return employee;

        }

        public async Task<Employee> DeleteEmployee(int id)
        {
            var employee = await _context.Employees.FindAsync(id); // Await the ValueTask to get the Employee object    
            if (employee == null)
            {
                throw new KeyNotFoundException($"Employee with ID {id} not found.");
            }
            _context.Employees.Remove(employee); // Pass the resolved Employee object
            await _context.SaveChangesAsync(); // Await SaveChangesAsync to persist changes
            return employee; // Return the deleted Employee object
        }

        public async Task<Employee> UpdateEmployee(int id, Employee employee)
        {
            var existingEmployee = await _context.Employees.FirstOrDefaultAsync(e => e.EmployeeId == id);

            if (existingEmployee == null)
            {
                throw new KeyNotFoundException($"Employee with ID {id} not found.");
            }

            // Update allowed fields
            existingEmployee.EmployeeName = employee.EmployeeName;
           
            existingEmployee.DepartmentId = employee.DepartmentId;

            await _context.SaveChangesAsync();

            return existingEmployee;
        }

    }

}
