using ApiCodeFirst.Interfaces;
using ApiCodeFirst.Models;
using ApiCodeFirst.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApiCodeFirst.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly EmployeeService _empService;
        public EmployeeController(EmployeeService empService)
        {
            _empService = empService;
        }

        [HttpGet]
        public async Task<IEnumerable<Employee>> Get()
        {
            return await _empService.GetAllEmployees();
        }

        [HttpGet("{id}")]

        public async Task<ActionResult<Employee>> GetById(int id)
        {
            return await _empService.GetEmployee(id);

        }

        [HttpPost]
        public async Task<ActionResult<Employee>> Post(Employee employee)
        {
            if (employee == null)
            {
                return BadRequest("Employee cannot be null");
            }
            return await _empService.AddEmployee(employee);

        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, Employee employee)
        {
            if (employee == null)
            {
                return BadRequest("Employee cannot be null");
            }

            if (id != employee.EmployeeId)
            {
                return BadRequest("Employee ID mismatch");
            }

            var updatedEmployee = await _empService.UpdateEmployee(id, employee);

            if (updatedEmployee == null)
            {
                return NotFound($"Employee with ID {id} not found");
            }

            return Ok(updatedEmployee); // Or NoContent() if you don’t want to return the body
        }
    }
    }
