using ApiCodeFirst.Interfaces;
using ApiCodeFirst.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApiCodeFirst.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TokenController : ControllerBase
    {
        private readonly EmployeeDbContext _con;
        private readonly IToken _tokenService;
        public TokenController(EmployeeDbContext con, IToken tokenService)
        {
            _con = con;
            _tokenService = tokenService;
        }
        [HttpPost]
        public async Task<IActionResult> Post(User userData)
        {
            if (userData != null && !string.IsNullOrEmpty(userData.Email) &&
            !string.IsNullOrEmpty(userData.Password))
            {
                var user = await GetUser(userData.Email, userData.Password,userData.Role);
                if (user != null)
                {
                    var token = _tokenService.GenerateToken(user);

                    return Ok(new { token });

                }
                else
                {
                    return BadRequest("Invalid credentials");
                }
            }
            else
            {
                return BadRequest("Invalid request data");
            }
        }
        private async Task<User> GetUser(string email, string password,string Role)
        {
            return await _con.Users.FirstOrDefaultAsync(u => u.Email == email &&
            u.Password == password && u.Role==Role) ?? new Models.User();
        }
    }
}
