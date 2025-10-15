using OnlinePharmacyPortal.Core.Enums;

namespace OnlinePharmacyPortal.Core.DTOs
{
    public class OrderReadDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public bool IsDeleted { get; set; }
        public OrderStatus Status { get; set; } = OrderStatus.Placed;

        // Items included for detailed order view
        public List<OrderItemReadDto>? Items { get; set; }
    }
}
