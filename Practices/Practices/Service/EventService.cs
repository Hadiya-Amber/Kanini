using Microsoft.EntityFrameworkCore;
using Practices.Data;
using Practices.Interface;
using Practices.Models;

namespace Practices.Service
{
    public class EventService : IEventService
    {
        public readonly EventDbContext _context;
        public EventService(EventDbContext context)
        {
            _context = context;
        }

        public async Task<Event> CreateEvent(Event newEvent)
        {
            _context.Events.Add(newEvent);
            await _context.SaveChangesAsync();
            return newEvent;
        }

        public async Task<IEnumerable<Event>> GetAllEvents()
        {
            return await _context.Events
                .Include(e => e.Sessions)
                .ThenInclude(s => s.Participants)
                .ToListAsync();
        }

        public async Task<Event> GetEventById(int id)
        {
            return await _context.Events.FirstOrDefaultAsync(e=>e.EventId==id);
        }

        public async Task<Event> UpdateEvent(int id, Event updatedEvent)
        {
            var exist = await _context.Events.FindAsync(id);
            if (exist == null)
            {
                throw new Exception("Event not found");
            }
            // Apply changes
            exist.Title = updatedEvent.Title;
            exist.Description = updatedEvent.Description;
            exist.Location = updatedEvent.Location;
            exist.Date = updatedEvent.Date;

            await _context.SaveChangesAsync();
            return exist;
        }
        public async Task<bool> DeleteEvent(int id)
        {
            var exist=await _context.Events.FindAsync(id);
            if(exist==null) 
            {
                throw new Exception("Event not found");
            }
           _context.Events.Remove(exist);
           await _context.SaveChangesAsync();
            return true;
        }
    }
}
