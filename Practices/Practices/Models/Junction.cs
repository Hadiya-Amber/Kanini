namespace Practices.Models
{
    public class Junction
    {
        public int SessionId { get; set; }
        public Session Sessions { get; set; }
        public int ParticipantId { get; set; }
        public Participant Participants { get; set; }
    }
}
