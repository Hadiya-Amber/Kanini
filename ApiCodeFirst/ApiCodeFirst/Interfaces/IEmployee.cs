using ApiCodeFirst.Models;

namespace ApiCodeFirst.Interfaces
{
    public interface IEmployee
    {
        Task<IEnumerable<Employee>> GetAllEmployees();
        Task<Employee> GetEmployee(int id);

        Task<Employee> AddEmployee(Employee employee);
        Task<Employee> UpdateEmployee(int id, Employee employee);  
        Task<Employee> DeleteEmployee(int id);
    }
}
