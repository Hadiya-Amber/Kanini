namespace OnlinePharmacyPortal.Core.DTOs
{
    public class AddressReadDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Label { get; set; } = null!;
        public string Street { get; set; } = null!;
        public string City { get; set; } = null!;
        public string State { get; set; } = null!;
        public string PostalCode { get; set; } = null!;
        public string Country { get; set; } = null!;
        public bool IsDefault { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}