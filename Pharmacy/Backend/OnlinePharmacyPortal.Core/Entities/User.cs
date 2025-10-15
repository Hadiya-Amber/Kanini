using OnlinePharmacyPortal.Core.Common;
using OnlinePharmacyPortal.Core.Enums;
using System.ComponentModel.DataAnnotations;

namespace OnlinePharmacyPortal.Core.Entities
{
    public class User : BaseEntity
    {
        [Required, MaxLength(100)]
        public string Name { get; set; } = null!;

        [Required, EmailAddress, MaxLength(150)]
        public string Email { get; set; } = null!;

        [Required]
        public string PasswordHash { get; set; } = null!;

        [Required]
        public UserRole Role { get; set; }

        [Phone]
        public string? Phone { get; set; }

        [Url]
        public string? ProfileImageUrl { get; set; }

        // Pharmacy-specific fields
        public DateTime? DateOfBirth { get; set; }

        [MaxLength(20)]
        public string? Gender { get; set; }

        [Phone]
        public string? EmergencyContact { get; set; }

        [MaxLength(50)]
        public string? PreferredPaymentMethod { get; set; }

        [MaxLength(500)]
        public string? HealthNotes { get; set; } // Allergies, ongoing treatments

        // Navigation properties
        public ICollection<Address>? Addresses { get; set; }
    }
}
