using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OnlinePharmacyPortal.Core.DTOs;
using OnlinePharmacyPortal.Core.Common;
using OnlinePharmacyPortal.Services.Interfaces;

namespace OnlinePharmacyPortal.API.Controllers
{
    [Route(Constants.Routes.ApiController)]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _service;
        private readonly ILogger<CategoriesController> _logger;

        public CategoriesController(ICategoryService service, ILogger<CategoriesController> logger)
        {
            _service = service;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

        [HttpGet(Constants.Routes.IdParameter)]
        public async Task<IActionResult> GetById(int id) => Ok(await _service.GetByIdAsync(id));

        [HttpPost]
        [Authorize(Roles = Constants.Roles.Admin)]
        public async Task<IActionResult> Create(CategoryCreateDto dto)
        {
            try
            {
                _logger.LogInformation("Creating category: {CategoryName}", dto.Name);
                var result = await _service.CreateAsync(dto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating category: {CategoryName}", dto.Name);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPut(Constants.Routes.IdParameter)]
        [Authorize(Roles = Constants.Roles.Admin)]
        public async Task<IActionResult> Update(int id, CategoryCreateDto dto) => Ok(await _service.UpdateAsync(id, dto));

        [HttpDelete(Constants.Routes.IdParameter)]
        [Authorize(Roles = Constants.Roles.Admin)]
        public async Task<IActionResult> Delete(int id) => Ok(await _service.DeleteAsync(id));
    }
}
