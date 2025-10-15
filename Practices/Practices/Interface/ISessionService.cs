using Practices.Models;

namespace Practices.Interface
{
    public interface ISessionService
    {
        Task<IEnumerable<Session>> GetSessionsByEventAsync(int eventId);
        Task<Session?> GetSessionByIdAsync(int sessionId);
    }
}
