namespace OnlinePharmacyPortal.Core.DTOs
{
    public class MedicineReadDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public decimal Price { get; set; }
        public DateTime ExpiryDate { get; set; }
        public string? Description { get; set; }

        // Convert byte[] to Base64 for frontend display
        public string? ImageData { get; set; }

        public int CategoryId { get; set; }
        public string? CategoryName { get; set; } // optional for convenience
        public DateTime CreatedDate { get; set; }
        public bool IsDeleted { get; set; }
    }
}
