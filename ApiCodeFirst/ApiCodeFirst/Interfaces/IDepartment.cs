using ApiCodeFirst.Models;

namespace ApiCodeFirst.Interfaces
{
    public interface IDepartment
    {
        Task<IEnumerable<Department>> GetAllDepartments();
       Task<Department> GetDepartment(int id);

        Task<Department> AddDepartment(Department department);
        Task<Department> UpdateDepartment(int id, Department department);
        Task<Department> DeleteDepartment(int id);
    }
}
