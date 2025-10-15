using System.ComponentModel.DataAnnotations;

namespace OnlinePharmacyPortal.Core.DTOs
{
    public class AddressCreateDto
    {
        [Required, MaxLength(100)]
        public string Label { get; set; } = null!;

        [Required, MaxLength(200)]
        public string Street { get; set; } = null!;

        [Required, MaxLength(100)]
        public string City { get; set; } = null!;

        [Required, MaxLength(100)]
        public string State { get; set; } = null!;

        [Required, MaxLength(10)]
        public string PostalCode { get; set; } = null!;

        [MaxLength(100)]
        public string Country { get; set; } = "India";

        public bool IsDefault { get; set; } = false;
    }
}