namespace OnlinePharmacyPortal.Core.DTOs
{
    public class PrescriptionReadDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string? UserEmail { get; set; }

        public string FileName { get; set; } = null!;
        public string FileUrl { get; set; } = null!;

        public DateTime UploadedDate { get; set; }
        public string? Notes { get; set; }

        // ✅ Exact status (Pending, Verified, Rejected)
        public string Status { get; set; } = "Pending";

        // ✅ Quick check flag (UI convenience)
        public bool IsVerified { get; set; }

        // ✅ Pharmacist verification info
        public int? VerifiedById { get; set; }
        public string? VerifiedByName { get; set; }
        public DateTime? VerifiedAt { get; set; }
        public string? Remarks { get; set; }
    }
}
