namespace OnlinePharmacyPortal.Core.DTOs
{
    public class AuditLogReadDto
    {
        public int Id { get; set; }
        public string TableName { get; set; } = null!;
        public string Action { get; set; } = null!;
        public string? OldValues { get; set; }
        public string? NewValues { get; set; }
        public string ChangedBy { get; set; } = null!;
        public DateTime CreatedDate { get; set; }
    }
}
