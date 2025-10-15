using OnlinePharmacyPortal.Core.DTOs;
using OnlinePharmacyPortal.Core.Entities;
using OnlinePharmacyPortal.Core.Enums;
using OnlinePharmacyPortal.Core.Interfaces;
using Microsoft.Extensions.Logging;

namespace OnlinePharmacyPortal.Services.Implementations
{
    public class PrescriptionService : IPrescriptionService
    {
        private readonly IGenericRepository<Prescription> _prescriptionRepo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly string _uploadFolder;
        private readonly ILogger<PrescriptionService> _logger;

        public PrescriptionService(IGenericRepository<Prescription> prescriptionRepo,
                                   IUnitOfWork unitOfWork,
                                   ILogger<PrescriptionService> logger)
        {
            _prescriptionRepo = prescriptionRepo;
            _unitOfWork = unitOfWork;
            _logger = logger;
            // Store uploads in project wwwroot/uploads/prescriptions
            _uploadFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "prescriptions");
            if (!Directory.Exists(_uploadFolder))
                Directory.CreateDirectory(_uploadFolder);
        }

        public async Task<PrescriptionReadDto> UploadAsync(PrescriptionCreateDto dto, int userId, string userEmail)
        {
            _logger.LogInformation("Uploading prescription for user: {UserId}, FileName: {FileName}", userId, dto.FileName);
            
            if (dto.FileContent == null || dto.FileContent.Length == 0)
                throw new Exception("No file provided");

            // Save file physically
            var originalFileName = dto.FileContent.FileName ?? dto.FileName ?? "prescription.pdf";
            var fileName = $"{Guid.NewGuid()}_{originalFileName}";
            var filePath = Path.Combine(_uploadFolder, fileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await dto.FileContent.CopyToAsync(stream);
            }

            // Relative URL to serve file via API / static files
            var relativeUrl = $"uploads/prescriptions/{fileName}";

            var prescription = new Prescription
            {
                UserId = userId,
                FileName = originalFileName,
                FileUrl = relativeUrl,
                Status = PrescriptionStatus.Pending,
                Notes = dto.Notes,
                CreatedDate = DateTime.UtcNow
            };

            await _prescriptionRepo.AddAsync(prescription);
            await _unitOfWork.CompleteAsync();

            _logger.LogInformation("Prescription uploaded successfully with ID: {PrescriptionId}", prescription.Id);
            return MapToReadDto(prescription);
        }


        public async Task<PrescriptionReadDto> VerifyAsync(int id, bool isVerified, int pharmacistId, string pharmacistName, string? remarks = null)
        {
            _logger.LogInformation("Verifying prescription: {PrescriptionId}, IsVerified: {IsVerified}, PharmacistId: {PharmacistId}", id, isVerified, pharmacistId);
            
            var prescription = await _prescriptionRepo.GetByIdAsync(id);
            if (prescription == null || prescription.IsDeleted) return null!;

            prescription.Status = isVerified ? PrescriptionStatus.Verified : PrescriptionStatus.Rejected;
            prescription.VerifiedById = pharmacistId;
            prescription.VerifiedByName = pharmacistName;
            prescription.VerifiedAt = DateTime.UtcNow;
            if (!string.IsNullOrEmpty(remarks))
                prescription.Remarks = remarks;

            await _unitOfWork.CompleteAsync();
            
            _logger.LogInformation("Prescription verification completed: {PrescriptionId}, Status: {Status}", id, prescription.Status);
            return MapToReadDto(prescription);
        }

        public async Task<IEnumerable<PrescriptionReadDto>> GetAllAsync()
        {
            var prescriptions = await _prescriptionRepo.GetAllAsync();
            var result = new List<PrescriptionReadDto>();
            foreach (var prescription in prescriptions.Where(p => !p.IsDeleted).OrderByDescending(p => p.CreatedDate))
            {
                var user = await _unitOfWork.UserRepository.GetByIdAsync(prescription.UserId);
                var userEmail = user?.Email;
                result.Add(MapToReadDto(prescription, userEmail));
            }
            return result;
        }

        public async Task<IEnumerable<PrescriptionReadDto>> GetByUserIdAsync(int userId)
        {
            var prescriptions = await _prescriptionRepo.GetAllAsync();
            var result = new List<PrescriptionReadDto>();
            foreach (var prescription in prescriptions.Where(p => !p.IsDeleted && p.UserId == userId).OrderByDescending(p => p.CreatedDate))
            {
                result.Add(MapToReadDto(prescription));
            }
            return result;
        }

        public async Task<PrescriptionReadDto> GetByIdAsync(int id)
        {
            var prescription = await _prescriptionRepo.GetByIdAsync(id);
            if (prescription == null || prescription.IsDeleted) return null!;
            return MapToReadDto(prescription);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var prescription = await _prescriptionRepo.GetByIdAsync(id);
            if (prescription == null || prescription.IsDeleted) return false;

            prescription.IsDeleted = true;
            await _unitOfWork.CompleteAsync();
            return true;
        }

        private PrescriptionReadDto MapToReadDto(Prescription prescription, string? userEmail = null)
        {
            return new PrescriptionReadDto
            {
                Id = prescription.Id,
                UserId = prescription.UserId,
                UserEmail = userEmail,
                FileName = prescription.FileName,
                FileUrl = prescription.FileUrl,
                UploadedDate = prescription.CreatedDate,
                Notes = prescription.Notes,
                Remarks = prescription.Remarks,
                Status = prescription.Status.ToString(),
                IsVerified = prescription.Status == PrescriptionStatus.Verified,
                VerifiedById = prescription.VerifiedById,
                VerifiedByName = prescription.VerifiedByName,
                VerifiedAt = prescription.VerifiedAt
            };
        }
    }
}
