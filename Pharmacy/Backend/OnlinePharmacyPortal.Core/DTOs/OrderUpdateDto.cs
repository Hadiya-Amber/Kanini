using OnlinePharmacyPortal.Core.Enums;
using System.ComponentModel.DataAnnotations;

namespace OnlinePharmacyPortal.Core.DTOs
{
    public class OrderUpdateDto
    {
        [Required]
        public int Id { get; set; }

        [Required]
        public OrderStatus Status { get; set; }
    }
}
