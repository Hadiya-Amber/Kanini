using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlinePharmacyPortal.Core.DTOs;
using OnlinePharmacyPortal.Core.Common;
using OnlinePharmacyPortal.Services.Interfaces;

namespace OnlinePharmacyPortal.API.Controllers
{
    [Route(Constants.Routes.ApiController)]
    [ApiController]
    public class MedicinesController : ControllerBase
    {
        private readonly IMedicineService _medicineService;

        public MedicinesController(IMedicineService medicineService)
        {
            _medicineService = medicineService;
        }

        // GET: api/Medicines
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MedicineReadDto>>> GetAll()
        {
            var medicines = await _medicineService.GetAllAsync();
            return Ok(medicines);
        }

        // GET: api/Medicines/5
        [HttpGet(Constants.Routes.IdParameter)]
        public async Task<ActionResult<MedicineReadDto>> GetById(int id)
        {
            try
            {
                var medicine = await _medicineService.GetByIdAsync(id);
                return Ok(medicine);
            }
            catch
            {
                return NotFound(new { Message = Constants.ErrorMessages.MedicineNotFound });
            }
        }

        // GET: api/Medicines/ByCategory/2
        [HttpGet(Constants.Routes.ByCategoryId)]
        public async Task<ActionResult<IEnumerable<MedicineReadDto>>> GetByCategory(int categoryId)
        {
            var medicines = await _medicineService.GetByCategoryAsync(categoryId);
            return Ok(medicines);
        }

        // GET: api/Medicines/ByCategoryName/Paracetamol
        [HttpGet(Constants.Routes.ByCategoryName)]
        public async Task<ActionResult<IEnumerable<MedicineReadDto>>> GetByCategoryName(string categoryName)
        {
            var medicines = await _medicineService.GetByCategoryNameAsync(categoryName);
            if (!medicines.Any())
                return NotFound(new { Message = Constants.ErrorMessages.NoMedicinesInCategory });
            return Ok(medicines);
        }

        // POST: api/Medicines
        [HttpPost]
        [Authorize(Roles = Constants.Roles.Admin)]
        public async Task<ActionResult<MedicineReadDto>> Create([FromBody] MedicineCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (dto.ImageData == null || dto.ImageData.Length == 0)
                return BadRequest(new { Message = Constants.ErrorMessages.ImageDataRequired });

            var created = await _medicineService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        // PUT: api/Medicines/5
        [HttpPut(Constants.Routes.IdParameter)]
        [Authorize(Roles = Constants.Roles.Admin)]
        public async Task<ActionResult<MedicineReadDto>> Update(int id, [FromBody] MedicineCreateDto dto)
        {
            try
            {
                var updated = await _medicineService.UpdateAsync(id, dto);
                return Ok(updated);
            }
            catch
            {
                return NotFound(new { Message = Constants.ErrorMessages.MedicineNotFound });
            }
        }

        // DELETE: api/Medicines/5
        [HttpDelete(Constants.Routes.IdParameter)]
        [Authorize(Roles = Constants.Roles.Admin)]
        public async Task<ActionResult> Delete(int id)
        {
            var deleted = await _medicineService.DeleteAsync(id);
            if (!deleted) return NotFound(new { Message = Constants.ErrorMessages.MedicineNotFound });
            return NoContent();
        }
    }
}
