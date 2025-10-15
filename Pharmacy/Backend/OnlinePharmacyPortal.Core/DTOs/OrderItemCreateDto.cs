using System.ComponentModel.DataAnnotations;

namespace OnlinePharmacyPortal.Core.DTOs
{
    public class OrderItemCreateDto
    {
        [Required]
        public int MedicineId { get; set; }

        [Required]
        public int Quantity { get; set; }
    }
}
