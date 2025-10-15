namespace OnlinePharmacyPortal.Core.DTOs
{
    public class OrderItemReadDto
    {
        public int Id { get; set; }
        public int MedicineId { get; set; }
        public string? MedicineName { get; set; } // optional for convenience
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }
}
