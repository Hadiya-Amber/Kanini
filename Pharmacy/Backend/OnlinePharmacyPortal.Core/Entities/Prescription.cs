using OnlinePharmacyPortal.Core.Common;
using OnlinePharmacyPortal.Core.Enums;
using System.ComponentModel.DataAnnotations;

namespace OnlinePharmacyPortal.Core.Entities
{
    public class Prescription : BaseEntity
    {
        [Required]
        public int UserId { get; set; }
        public User? User { get; set; }

        [Required, MaxLength(255)]
        public string FileName { get; set; } = null!;


        [Required, MaxLength(255)]
        public string FileUrl { get; set; } = null!;

        [Required]
        public PrescriptionStatus Status { get; set; } = PrescriptionStatus.Pending;

        [MaxLength(500)]
        public string? Remarks { get; set; }

        public int? VerifiedById { get; set; }
        public string? VerifiedByName { get; set; }
        public DateTime? VerifiedAt { get; set; }
        public string? Notes { get; set; }
    }
}
