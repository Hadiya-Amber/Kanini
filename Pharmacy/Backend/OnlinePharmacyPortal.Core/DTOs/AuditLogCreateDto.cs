using System.ComponentModel.DataAnnotations;

namespace OnlinePharmacyPortal.Core.DTOs
{
    public class AuditLogCreateDto
    {
        [Required]
        public string TableName { get; set; } = null!;

        [Required]
        public string Action { get; set; } = null!;

        public string? OldValues { get; set; }
        public string? NewValues { get; set; }

        [Required]
        public string ChangedBy { get; set; } = null!;
    }
}
