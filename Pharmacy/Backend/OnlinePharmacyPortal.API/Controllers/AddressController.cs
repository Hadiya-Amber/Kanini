using Microsoft.AspNetCore.Mvc;
using OnlinePharmacyPortal.Core.Entities;
using OnlinePharmacyPortal.Core.Interfaces;

namespace OnlinePharmacyPortal.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AddressController : ControllerBase
    {
        private readonly IAddressService _addressService;

        public AddressController(IAddressService addressService)
        {
            _addressService = addressService;
        }

        [HttpGet("user/{userId}")]
        public async Task<ActionResult<IEnumerable<Address>>> GetByUserId(int userId)
        {
            var addresses = await _addressService.GetByUserIdAsync(userId);
            return Ok(addresses);
        }

        [HttpPost]
        public async Task<ActionResult<Address>> Create([FromBody] Address address)
        {
            var createdAddress = await _addressService.CreateAsync(address);
            return CreatedAtAction(nameof(GetById), new { id = createdAddress.Id }, createdAddress);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Address>> GetById(int id)
        {
            var address = await _addressService.GetByIdAsync(id);
            if (address == null)
                return NotFound();
            return Ok(address);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Address>> Update(int id, [FromBody] Address address)
        {
            address.Id = id;
            var updatedAddress = await _addressService.UpdateAsync(address);
            return Ok(updatedAddress);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _addressService.DeleteAsync(id);
            return NoContent();
        }

        [HttpPut("{id}/set-default")]
        public async Task<IActionResult> SetDefault(int id)
        {
            await _addressService.SetDefaultAsync(id);
            return NoContent();
        }
    }
}