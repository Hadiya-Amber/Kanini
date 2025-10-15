using System.ComponentModel.DataAnnotations;

namespace OnlinePharmacyPortal.Core.DTOs
{
    public class OrderCreateDto
    {
       
        [Required]
        [MinLength(1, ErrorMessage = "At least one order item is required.")]
        public List<OrderItemCreateDto> Items { get; set; } = new();
        public int? PrescriptionId { get; set; }
    }
}
