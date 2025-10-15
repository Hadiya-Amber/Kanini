using System.ComponentModel.DataAnnotations;

namespace ApiCodeFirst.Models
{
    public class Department
    {
        [Key]
        public int DepartmentId { get; set; }

        [Required]
        public string DepartmentName { get; set; }

        // Navigation property (One-to-Many)
        public ICollection<Employee>? Employees { get; set; }
    }
}
