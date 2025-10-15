using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Practices.DTO;
using Practices.Interface;
using Practices.Models;

namespace Practices.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventController : ControllerBase
    {
        private readonly IEventService _service;
        public EventController(IEventService service)
        {
            this._service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllEvents()
        {
            var events = await _service.GetAllEvents();
            return Ok(events);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetEventById(int id)
        {
            var evnt = await _service.GetEventById(id);
            if (evnt == null)
            {
                return NotFound();
            }
            return Ok(evnt);
        }
        [HttpPost]
        public async Task<IActionResult> CreateEvent([FromBody] EventDTO dto)
        {
           var created= await _service.CreateEvent(
               new Event { 
                   Title = dto.Title, 
                   Description = dto.Description, 
                   Location = dto.Location, 
                   Date = dto.Date });
            return Ok(created);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEvent(int id, [FromBody] EventDTO dto)
        {
           var updated= await _service.UpdateEvent(id, 
               new Event { 
                   Title = dto.Title, 
                   Description = dto.Description, 
                   Location = dto.Location, 
                   Date = dto.Date });
            return Ok(updated);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEvent(int id)
        {
            var deleted=await _service.DeleteEvent(id);
            return Ok(deleted);
        }

    }
}
