using OnlinePharmacyPortal.Core.Common;
using System.ComponentModel.DataAnnotations;

namespace OnlinePharmacyPortal.Core.Entities
{
    public class AuditLog : BaseEntity
    {
        [Required, MaxLength(50)]
        public string TableName { get; set; } = null!;

        [Required, MaxLength(20)]
        public string Action { get; set; } = null!;  // Create/Update/Delete

        [MaxLength(2000)]
        public string? OldValues { get; set; }

        [MaxLength(2000)]
        public string? NewValues { get; set; }

        [MaxLength(100)]
        public string? ChangedBy { get; set; } // Email/Username
    }
}
