using System.ComponentModel.DataAnnotations;

namespace OnlinePharmacyPortal.Core.DTOs
{
    public class UserProfileUpdateDto
    {
        [Required]
        public string Name { get; set; } = null!;

        [Phone]
        public string? Phone { get; set; }

        public DateTime? DateOfBirth { get; set; }
        public string? Gender { get; set; }
        public string? EmergencyContact { get; set; }
        public string? PreferredPaymentMethod { get; set; }
        public string? HealthNotes { get; set; }
        public string? ProfileImageUrl { get; set; }
    }
}