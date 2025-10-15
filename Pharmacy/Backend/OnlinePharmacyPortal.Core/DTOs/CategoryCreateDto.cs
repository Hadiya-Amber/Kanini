using System.ComponentModel.DataAnnotations;

namespace OnlinePharmacyPortal.Core.DTOs
{
    public class CategoryCreateDto
    {
        [Required]
        public string Name { get; set; } = null!;

        public string? Description { get; set; }
        public string? ImageUrl { get; set; }
    }
}
