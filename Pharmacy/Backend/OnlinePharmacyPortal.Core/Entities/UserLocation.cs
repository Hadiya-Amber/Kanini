using OnlinePharmacyPortal.Core.Common;
using System.ComponentModel.DataAnnotations;

namespace OnlinePharmacyPortal.Core.Entities
{
    public class UserLocation : BaseEntity
    {
        [Required]
        public int UserId { get; set; }
        
        [Required]
        public double Latitude { get; set; }
        
        [Required]
        public double Longitude { get; set; }
        
        public double? Accuracy { get; set; }
        
        [MaxLength(100)]
        public string? Address { get; set; }
        
        [MaxLength(50)]
        public string? City { get; set; }
        
        [MaxLength(50)]
        public string? State { get; set; }
        
        [MaxLength(20)]
        public string? PostalCode { get; set; }
        
        public DateTime LocationTimestamp { get; set; }
        
        // Navigation property
        public virtual User User { get; set; } = null!;
    }
}