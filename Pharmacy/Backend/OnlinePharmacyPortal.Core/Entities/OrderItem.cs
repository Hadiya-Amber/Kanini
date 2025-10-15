using OnlinePharmacyPortal.Core.Common;
using System.ComponentModel.DataAnnotations;

namespace OnlinePharmacyPortal.Core.Entities
{
    public class OrderItem : BaseEntity
    {
        [Required]
        public int OrderId { get; set; }
        public Order? Order { get; set; }

        [Required]
        public int MedicineId { get; set; }
        public Medicine? Medicine { get; set; }

        [Required, Range(1, 1000)]
        public int Quantity { get; set; }

        [Required, Range(0.01, 100000)]
        public decimal Price { get; set; }
    }
}
