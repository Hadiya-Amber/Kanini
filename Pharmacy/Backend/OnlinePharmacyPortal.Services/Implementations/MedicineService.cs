using OnlinePharmacyPortal.Core.DTOs;
using OnlinePharmacyPortal.Core.Entities;
using OnlinePharmacyPortal.Core.Interfaces;
using OnlinePharmacyPortal.Core.Common;
using OnlinePharmacyPortal.Services.Interfaces;
using Microsoft.Extensions.Logging;

namespace OnlinePharmacyPortal.Services.Implementations
{
    public class MedicineService : IMedicineService
    {
        private readonly IGenericRepository<Medicine> _medicineRepo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IGenericRepository<Category> _categoryRepo;
        private readonly ILogger<MedicineService> _logger;

        public MedicineService(
            IGenericRepository<Medicine> medicineRepo,
            IUnitOfWork unitOfWork,
            IGenericRepository<Category> categoryRepo,
            ILogger<MedicineService> logger)
        {
            _medicineRepo = medicineRepo;
            _unitOfWork = unitOfWork;
            _categoryRepo = categoryRepo;
            _logger = logger;
        }

        // CREATE
        public async Task<MedicineReadDto> CreateAsync(MedicineCreateDto dto)
        {
            _logger.LogInformation("Creating medicine: {MedicineName}, CategoryId: {CategoryId}, Price: {Price}", dto.Name, dto.CategoryId, dto.Price);
            
            try
            {
                _logger.LogDebug("Validating medicine data: {MedicineName}", dto.Name);
                
                if (dto.Price <= 0)
                {
                    _logger.LogWarning("Invalid price for medicine: {MedicineName}, Price: {Price}", dto.Name, dto.Price);
                    throw new ArgumentException("Price must be greater than zero");
                }
                
                if (dto.ExpiryDate <= DateTime.UtcNow)
                {
                    _logger.LogWarning("Invalid expiry date for medicine: {MedicineName}, ExpiryDate: {ExpiryDate}", dto.Name, dto.ExpiryDate);
                }
                
                var medicine = new Medicine
                {
                    Name = dto.Name,
                    Description = dto.Description,
                    Price = dto.Price,
                    CategoryId = dto.CategoryId,
                    ExpiryDate = dto.ExpiryDate,
                    ImageData = dto.ImageData,
                    CreatedDate = DateTime.UtcNow,
                    IsDeleted = false
                };

                _logger.LogDebug("Adding medicine to repository: {MedicineName}", dto.Name);
                await _medicineRepo.AddAsync(medicine);
                await _unitOfWork.CompleteAsync();

                _logger.LogInformation("Medicine created successfully: {MedicineId}, Name: {MedicineName}", medicine.Id, medicine.Name);
                return MapToReadDto(medicine);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create medicine: {MedicineName}, Error: {ErrorMessage}", dto.Name, ex.Message);
                throw;
            }
        }

        // UPDATE
        public async Task<MedicineReadDto> UpdateAsync(int id, MedicineCreateDto dto)
        {
            _logger.LogInformation("Updating medicine: {MedicineId}, Name: {MedicineName}", id, dto.Name);
            
            try
            {
                var medicine = await _medicineRepo.GetByIdAsync(id);
                if (medicine == null || medicine.IsDeleted)
                {
                    _logger.LogWarning("Medicine not found for update: {MedicineId}", id);
                    throw new Exception(Constants.ErrorMessages.MedicineNotFound);
                }

                _logger.LogDebug("Updating medicine fields: {MedicineId}", id);
                
                if (dto.Price <= 0)
                {
                    _logger.LogWarning("Invalid price for medicine update: {MedicineId}, Price: {Price}", id, dto.Price);
                    throw new ArgumentException("Price must be greater than zero");
                }

                medicine.Name = dto.Name;
                medicine.Description = dto.Description;
                medicine.Price = dto.Price;
                medicine.CategoryId = dto.CategoryId;
                medicine.ExpiryDate = dto.ExpiryDate;

                // Update ImageData if provided
                if (dto.ImageData != null && dto.ImageData.Length > 0)
                {
                    _logger.LogDebug("Updating medicine image: {MedicineId}, ImageSize: {ImageSize} bytes", id, dto.ImageData.Length);
                    medicine.ImageData = dto.ImageData;
                }

                await _unitOfWork.CompleteAsync();
                _logger.LogInformation("Medicine updated successfully: {MedicineId}", id);
                return MapToReadDto(medicine);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to update medicine: {MedicineId}, Error: {ErrorMessage}", id, ex.Message);
                throw;
            }
        }

        // GET ALL
        public async Task<IEnumerable<MedicineReadDto>> GetAllAsync()
        {
            _logger.LogDebug("Getting all medicines");
            
            try
            {
                var medicines = await _medicineRepo.GetAllAsync();
                var activeMedicines = medicines
                    .Where(m => !m.IsDeleted)
                    .OrderByDescending(m => m.CreatedDate);
                    
                _logger.LogInformation("Retrieved {MedicineCount} active medicines", activeMedicines.Count());
                return activeMedicines.Select(MapToReadDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get all medicines: {ErrorMessage}", ex.Message);
                throw;
            }
        }

        // GET BY ID
        public async Task<MedicineReadDto> GetByIdAsync(int id)
        {
            _logger.LogDebug("Getting medicine by ID: {MedicineId}", id);
            
            try
            {
                var medicine = await _medicineRepo.GetByIdAsync(id);
                if (medicine == null || medicine.IsDeleted)
                {
                    _logger.LogWarning("Medicine not found: {MedicineId}", id);
                    throw new Exception(Constants.ErrorMessages.MedicineNotFound);
                }

                _logger.LogTrace("Medicine retrieved successfully: {MedicineId}", id);
                return MapToReadDto(medicine);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get medicine: {MedicineId}, Error: {ErrorMessage}", id, ex.Message);
                throw;
            }
        }

        // DELETE (soft delete)
        public async Task<bool> DeleteAsync(int id)
        {
            _logger.LogInformation("Deleting medicine: {MedicineId}", id);
            
            try
            {
                var medicine = await _medicineRepo.GetByIdAsync(id);
                if (medicine == null) 
                {
                    _logger.LogWarning("Medicine not found for deletion: {MedicineId}", id);
                    return false;
                }
                
                if (medicine.IsDeleted)
                {
                    _logger.LogWarning("Medicine already deleted: {MedicineId}", id);
                    return false;
                }

                _logger.LogDebug("Soft deleting medicine: {MedicineId}, Name: {MedicineName}", id, medicine.Name);
                medicine.IsDeleted = true;
                await _unitOfWork.CompleteAsync();
                
                _logger.LogInformation("Medicine deleted successfully: {MedicineId}, Name: {MedicineName}", id, medicine.Name);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to delete medicine: {MedicineId}, Error: {ErrorMessage}", id, ex.Message);
                throw;
            }
        }

        // GET BY CATEGORY ID
        public async Task<IEnumerable<MedicineReadDto>> GetByCategoryAsync(int categoryId)
        {
            _logger.LogDebug("Getting medicines by category: {CategoryId}", categoryId);
            
            try
            {
                var medicines = await _medicineRepo.GetAllAsync();
                var categoryMedicines = medicines
                    .Where(m => !m.IsDeleted && m.CategoryId == categoryId)
                    .OrderByDescending(m => m.CreatedDate);
                    
                _logger.LogInformation("Retrieved {MedicineCount} medicines for category: {CategoryId}", categoryMedicines.Count(), categoryId);
                return categoryMedicines.Select(MapToReadDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get medicines by category: {CategoryId}, Error: {ErrorMessage}", categoryId, ex.Message);
                throw;
            }
        }

        // GET BY CATEGORY NAME
        public async Task<IEnumerable<MedicineReadDto>> GetByCategoryNameAsync(string categoryName)
        {
            _logger.LogDebug("Getting medicines by category name: {CategoryName}", categoryName);
            
            try
            {
                var categories = await _categoryRepo.GetAllAsync();
                var category = categories.FirstOrDefault(c =>
                    !c.IsDeleted && c.Name.Equals(categoryName, StringComparison.OrdinalIgnoreCase));

                if (category == null)
                {
                    _logger.LogWarning("Category not found: {CategoryName}", categoryName);
                    return Enumerable.Empty<MedicineReadDto>();
                }

                var medicines = await _medicineRepo.GetAllAsync();
                var categoryMedicines = medicines
                    .Where(m => !m.IsDeleted && m.CategoryId == category.Id)
                    .OrderByDescending(m => m.CreatedDate);
                    
                _logger.LogInformation("Retrieved {MedicineCount} medicines for category name: {CategoryName}", categoryMedicines.Count(), categoryName);
                return categoryMedicines.Select(MapToReadDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get medicines by category name: {CategoryName}, Error: {ErrorMessage}", categoryName, ex.Message);
                throw;
            }
        }

        // Helper: Map Medicine entity to DTO
        private MedicineReadDto MapToReadDto(Medicine m) => new()
        {
            Id = m.Id,
            Name = m.Name,
            Description = m.Description,
            Price = m.Price,
            CategoryId = m.CategoryId,
            ExpiryDate = m.ExpiryDate,
            // Convert byte[] to Base64 string for frontend display
            ImageData = m.ImageData != null ? Convert.ToBase64String(m.ImageData) : null,
            CreatedDate = m.CreatedDate,
            IsDeleted = m.IsDeleted
        };
    }
}
