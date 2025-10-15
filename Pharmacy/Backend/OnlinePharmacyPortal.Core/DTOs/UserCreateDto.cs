using OnlinePharmacyPortal.Core.Enums;
using System.ComponentModel.DataAnnotations;

namespace OnlinePharmacyPortal.Core.DTOs
{
    public class UserCreateDto
    {
        [Required]
        public string Name { get; set; } = null!;

        [Required, EmailAddress]
        public string Email { get; set; } = null!;

        [Required, MinLength(6)]
        public string Password { get; set; } = null!;

        [Required]
        public UserRole Role { get; set; }

        [Phone]
        public string? Phone { get; set; }

        public DateTime? DateOfBirth { get; set; }
        public string? Gender { get; set; }
        public string? EmergencyContact { get; set; }
        public string? PreferredPaymentMethod { get; set; }
        public string? HealthNotes { get; set; }
    }
}
