using OnlinePharmacyPortal.Core.DTOs;

public interface IPrescriptionService
{
    Task<IEnumerable<PrescriptionReadDto>> GetAllAsync();
    Task<IEnumerable<PrescriptionReadDto>> GetByUserIdAsync(int userId);
    Task<PrescriptionReadDto> GetByIdAsync(int id);
    Task<PrescriptionReadDto> UploadAsync(PrescriptionCreateDto dto, int userId, string userEmail);

    // Updated VerifyAsync signature
    Task<PrescriptionReadDto> VerifyAsync(int id, bool isVerified, int pharmacistId, string pharmacistName, string? remarks = null);

    Task<bool> DeleteAsync(int id);
}
