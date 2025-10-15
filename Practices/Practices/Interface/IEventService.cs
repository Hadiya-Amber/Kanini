using Practices.Models;

namespace Practices.Interface
{
    public interface IEventService
    {
        Task<IEnumerable<Event>> GetAllEvents();
        Task<Event?> GetEventById(int id);
        Task<Event> CreateEvent(Event newEvent);
        Task<Event> UpdateEvent(int id, Event @event);
        Task<bool> DeleteEvent(int id);


    }
}
