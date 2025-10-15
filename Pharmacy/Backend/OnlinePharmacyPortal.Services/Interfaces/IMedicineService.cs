using OnlinePharmacyPortal.Core.DTOs;

namespace OnlinePharmacyPortal.Services.Interfaces
{
    public interface IMedicineService
    {
        Task<IEnumerable<MedicineReadDto>> GetAllAsync();
        Task<MedicineReadDto> GetByIdAsync(int id);
        Task<MedicineReadDto> CreateAsync(MedicineCreateDto dto);
        Task<MedicineReadDto> UpdateAsync(int id, MedicineCreateDto dto);
        Task<bool> DeleteAsync(int id);

        // Optional: filter by category
        Task<IEnumerable<MedicineReadDto>> GetByCategoryAsync(int categoryId);
        Task<IEnumerable<MedicineReadDto>> GetByCategoryNameAsync(string categoryName);

    }
}
