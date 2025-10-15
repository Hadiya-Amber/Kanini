using ApiCodeFirst.Models;
using ApiCodeFirst.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
[ApiController]
public class DepartmentController : ControllerBase
{
    private readonly DepartmentService _deptService;

    public DepartmentController(DepartmentService deptService)
    {
        _deptService = deptService;
    }

    [HttpGet]
    [Authorize(Roles = "user,admin")]
    public async Task<ActionResult<IEnumerable<Department>>> Get()
    {
        var departments = await _deptService.GetAllDepartments();
        return Ok(departments);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Department>> GetById(int id)
    {
        var dept = await _deptService.GetDepartment(id);
        if (dept == null)
        {
            return NotFound($"Department with ID {id} not found.");
        }
        return Ok(dept);
    }

    [HttpPost]
    [Authorize(Roles = "admin")]
    public async Task<ActionResult<Department>> Post([FromBody] Department department)
    {
        if (department == null)
        {
            return BadRequest("Department cannot be null");
        }

        var createdDept = await _deptService.AddDepartment(department);
        return CreatedAtAction(nameof(GetById), new { id = createdDept.DepartmentId }, createdDept);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "admin")]
    public async Task<ActionResult<Department>> Put(int id, [FromBody] Department department)
    {
        if (department == null)
        {
            return BadRequest("Department cannot be null");
        }

        if (id != department.DepartmentId)
        {
            return BadRequest("Department ID mismatch");
        }

        var updatedDepartment = await _deptService.UpdateDepartment(id, department);
        if (updatedDepartment == null)
        {
            return NotFound($"Department with ID {id} not found.");
        }
        return Ok(updatedDepartment);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "admin")]
    public async Task<ActionResult<Department>> Delete(int id)
    {
        var deletedDepartment = await _deptService.DeleteDepartment(id);
        if (deletedDepartment == null)
        {
            return NotFound($"Department with ID {id} not found.");
        }
        return Ok(deletedDepartment);
    }
}
