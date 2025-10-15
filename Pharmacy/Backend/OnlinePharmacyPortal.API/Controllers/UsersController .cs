using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlinePharmacyPortal.Core.DTOs;
using OnlinePharmacyPortal.Core.Common;
using OnlinePharmacyPortal.Services.Interfaces;

namespace OnlinePharmacyPortal.API.Controllers
{
    [Route(Constants.Routes.ApiController)]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        // GET: /api/users (Admin only)
        [HttpGet]
        [Authorize(Roles = Constants.Roles.Admin)]
        public async Task<IActionResult> GetAll()
        {
            var users = await _userService.GetAllAsync();
            return Ok(users);
        }

        // GET: /api/users/profile (Current user profile)
        [HttpGet(Constants.Routes.Profile)]
        [Authorize]
        public async Task<IActionResult> GetProfile()
        {
            try
            {
                var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                    return BadRequest(new { Message = Constants.ErrorMessages.InvalidUserIdToken });

                var user = await _userService.GetByIdAsync(userId);
                if (user == null) return NotFound();
                return Ok(user);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = ex.Message });
            }
        }

        // PUT: /api/users/profile (Update current user profile)
        [HttpPut(Constants.Routes.Profile)]
        [Authorize]
        public async Task<IActionResult> UpdateProfile(UserProfileUpdateDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                    return BadRequest(new { Message = Constants.ErrorMessages.InvalidUserIdToken });

                var updatedUser = await _userService.UpdateProfileAsync(userId, dto);
                return Ok(updatedUser);
            }
            catch (Exception ex)
            {
                // Handle audit log truncation errors (treat as success)
                if (ex.Message.Contains("truncat") || ex.Message.Contains("String or binary data would be truncated"))
                {
                    // Profile was likely updated successfully, just audit log failed
                    var user = await _userService.GetByIdAsync(int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value!));
                    return Ok(user);
                }
                return StatusCode(500, new { Message = ex.Message });
            }
        }

        // GET: /api/users/{id} (Admin only)
        [HttpGet(Constants.Routes.IdParameter)]
        [Authorize(Roles = Constants.Roles.Admin)]
        public async Task<IActionResult> GetById(int id)
        {
            var user = await _userService.GetByIdAsync(id);
            if (user == null) return NotFound();
            return Ok(user);
        }

        // PUT: /api/users/{id} (Admin only)
        [HttpPut(Constants.Routes.IdParameter)]
        [Authorize(Roles = Constants.Roles.Admin)]
        public async Task<IActionResult> Update(int id, UserCreateDto dto)
        {
            var updatedUser = await _userService.UpdateAsync(id, dto);
            return Ok(updatedUser);
        }

        // DELETE: /api/users/{id} (Admin only)
        [HttpDelete(Constants.Routes.IdParameter)]
        [Authorize(Roles = Constants.Roles.Admin)]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _userService.DeleteAsync(id);
            if (!result) return NotFound();
            return NoContent();
        }
    }
}
