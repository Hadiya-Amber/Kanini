using OnlinePharmacyPortal.Core.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OnlinePharmacyPortal.Core.Entities
{
    public class Medicine : BaseEntity
    {
        [Required, MaxLength(100)]
        public string Name { get; set; } = null!;

        [Required, Range(0.01, 100000)]
        public decimal Price { get; set; }

        [Required, DataType(DataType.Date)]
        public DateTime ExpiryDate { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }

        [Column(TypeName = Constants.ContentTypes.VarBinaryMax)]
        public byte[]? ImageData { get; set; }

        [Required]
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
    }
}
