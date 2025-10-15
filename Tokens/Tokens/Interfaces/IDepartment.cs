using Tokens.Models;

namespace Tokens.Interfaces
{
    public interface IDepartment
    {
        Task<IEnumerable<Department>> GetAllDepartments();
        Task<Department?> GetDepartmentById(int id);
        Task<Department?> GetDepartmentByName(string name);
        Task<Department> AddDepartment(Department department);
        Task<Department> UpdateDepartment(int id,Department department);
        Task<Department> DeleteDepartment(int id);
    }
}
