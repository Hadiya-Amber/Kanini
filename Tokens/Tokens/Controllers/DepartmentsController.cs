using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tokens.DTO;
using Tokens.Models;
using Tokens.Service;

namespace Tokens.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentsController : ControllerBase
    {
        private readonly DepartmentService _service;

        public DepartmentsController(DepartmentService service)
        {
            _service = service;
        }

        // GET: api/Departments
        [HttpGet]
        [Authorize(Roles = "Admin,User")]
        public async Task<ActionResult<IEnumerable<Department>>> GetDepartments()
        {
            var departments = await _service.GetAllDepartments();
            return Ok(departments);
        }

        // GET: api/Departments/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Department>> GetDepartment(int id)
        {
            var dept = await _service.GetDepartmentById(id);
            if (dept == null)
                return NotFound();

            return Ok(dept);
        }

        // PUT: api/Departments/5
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<Department>> PutDepartment(int id, Department department)
        {
            var updated = await _service.UpdateDepartment(id, department);
            if (updated == null)
                return NotFound();

            return Ok(updated);
        }

        // Replace the PostDepartment method with the following implementation to fix CS0841

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<Department>> PostDepartment(DepartmentDTO department)
        {
            // mapping of DTO with model
            var newDepartment = new Department
            {
                DeptName = department.DeptName
            };

            await _service.AddDepartment(newDepartment);
            return Ok(newDepartment);
        }

        // DELETE: api/Departments/5
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteDepartment(int id)
        {
            var delete = await _service.DeleteDepartment(id);
            _service.DeleteDepartment(id);
            return Ok(delete);
        }
    }
}
     