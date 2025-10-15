using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiCodeFirst.Models
{
    public class Employee
    {
        [Key]
        public int EmployeeId { get; set; }

        [Required]
  
        public string EmployeeName { get; set; }

        // Foreign Key
        public int DepartmentId { get; set; }

        // Navigation property (Many-to-One)
        [ForeignKey("DepartmentId")]
        public Department? Department { get; set; }
        public int Id { get; internal set; }
    }
}
