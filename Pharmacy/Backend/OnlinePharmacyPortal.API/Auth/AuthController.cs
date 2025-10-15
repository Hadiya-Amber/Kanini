using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using OnlinePharmacyPortal.Core.DTOs;
using OnlinePharmacyPortal.Core.Common;
using OnlinePharmacyPortal.Services.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace OnlinePharmacyPortal.API.Auth
{
    [Route(Constants.Routes.ApiController)]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly JwtSettings _jwtSettings;

        public AuthController(IUserService userService, IOptions<JwtSettings> jwtSettings)
        {
            _userService = userService;
            _jwtSettings = jwtSettings.Value;
        }

        // POST: /api/auth/register-customer (Public)
        [HttpPost(Constants.Routes.RegisterCustomer)]
        [AllowAnonymous]
        public async Task<IActionResult> RegisterCustomer(UserRegisterDto dto)
        {
            try
            {
                var user = await _userService.RegisterCustomerAsync(dto);
                return Ok(user);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // POST: /api/auth/register-pharmacist (Admin Only)
        [HttpPost(Constants.Routes.RegisterPharmacist)]
        [Authorize(Roles = Constants.Roles.Admin)]
        public async Task<IActionResult> RegisterPharmacist(UserCreateDto dto)
        {
            try
            {
                var user = await _userService.RegisterPharmacistAsync(dto);
                return Ok(user);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // POST: /api/auth/login
        [HttpPost(Constants.Routes.Login)]
        [AllowAnonymous]
        public async Task<IActionResult> Login(UserLoginDto dto)
        {
            var user = await _userService.LoginAsync(dto);
            if (user == null)
                return Unauthorized(new { message = Constants.ErrorMessages.InvalidCredentials });

            var token = GenerateJwtToken(user);

            return Ok(new
            {
                Token = token,
                Name = user.Name,
                Role = user.Role.ToString()
            });
        }

        // JWT Token Generation
        private string GenerateJwtToken(UserReadDto user)
        {
            var key = Encoding.ASCII.GetBytes(_jwtSettings.SecretKey);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Name),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role.ToString())
            };

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpiryMinutes),
                Issuer = _jwtSettings.Issuer,
                Audience = _jwtSettings.Audience,
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            return tokenHandler.WriteToken(tokenHandler.CreateToken(tokenDescriptor));
        }
    }
}
