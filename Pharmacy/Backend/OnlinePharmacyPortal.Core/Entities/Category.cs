using OnlinePharmacyPortal.Core.Common;
using System.ComponentModel.DataAnnotations;

namespace OnlinePharmacyPortal.Core.Entities
{
    public class Category : BaseEntity
    {
        [Required, MaxLength(50)]
        public string Name { get; set; } = null!;

        [MaxLength(200)]
        public string? Description { get; set; }

        [Url]
        public string? ImageUrl { get; set; }

        public ICollection<Medicine>? Medicines { get; set; }
    }
}
