using OnlinePharmacyPortal.Core.DTOs;

namespace OnlinePharmacyPortal.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<CategoryReadDto> GetByIdAsync(int id);
        Task<IEnumerable<CategoryReadDto>> GetAllAsync();
        Task<CategoryReadDto> CreateAsync(CategoryCreateDto dto);
        Task<CategoryReadDto> UpdateAsync(int id, CategoryCreateDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
