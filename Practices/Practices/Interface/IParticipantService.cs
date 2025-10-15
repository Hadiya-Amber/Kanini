using Practices.Models;

namespace Practices.Interface
{
    public interface IParticipantService
    {
        Task<Participant>RegisterParticipant(Participant participant);
        Task<IEnumerable<Participant>>GetBySessionId(int sessionId);
    }
}
