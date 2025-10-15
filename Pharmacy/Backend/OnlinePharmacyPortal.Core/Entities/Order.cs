using OnlinePharmacyPortal.Core.Common;
using OnlinePharmacyPortal.Core.Enums;
using System.ComponentModel.DataAnnotations;

namespace OnlinePharmacyPortal.Core.Entities
{
    public class Order : BaseEntity
    {
        [Required]
        public int UserId { get; set; }
        public User? User { get; set; }

        [Required]
        public OrderStatus Status { get; set; } = OrderStatus.Placed;

        [Required, Range(0.01, 100000)]
        public decimal TotalAmount { get; set; }

        public ICollection<OrderItem>? Items { get; set; }
    }
}
