using OnlinePharmacyPortal.Core.Enums;

namespace OnlinePharmacyPortal.Core.DTOs
{
    public class UserReadDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public UserRole Role { get; set; }
        public string? Phone { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Gender { get; set; }
        public string? EmergencyContact { get; set; }
        public string? PreferredPaymentMethod { get; set; }
        public string? HealthNotes { get; set; }
        public string? ProfileImageUrl { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
