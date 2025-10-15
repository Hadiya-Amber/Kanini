using Tokens.Interfaces;
using Tokens.Models;

namespace Tokens.Service
{
    public class DepartmentService
    {
        private readonly IDepartment _departmentRepo;
        public DepartmentService(IDepartment departmentRepo)
        {
            _departmentRepo = departmentRepo;
        }
        public async Task<IEnumerable<Department>> GetAllDepartments()
        {
            return await _departmentRepo.GetAllDepartments();
        }
        public async Task<Department?> GetDepartmentById(int id)
        {
            return await _departmentRepo.GetDepartmentById(id);
        }
        public async Task<Department?> GetDepartmentByName(string name)
        {
            return await _departmentRepo.GetDepartmentByName(name);
        }
        public async Task<Department> AddDepartment(Department department)
        {
            return await _departmentRepo.AddDepartment(department);
        }
        public async Task<Department> UpdateDepartment(int id,Department department)
        {
            return await _departmentRepo.UpdateDepartment(id,department);
        }
        public async Task<Department> DeleteDepartment(int id)
        {
            return await _departmentRepo.DeleteDepartment(id);
        }
    }
}
