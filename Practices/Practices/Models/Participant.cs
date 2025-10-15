using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Practices.Models
{
    public class Participant
    {
        [Key]
        public int ParticipantId { get; set; }
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public ICollection<Junction>? Junctions { get; set; }
    }
}
