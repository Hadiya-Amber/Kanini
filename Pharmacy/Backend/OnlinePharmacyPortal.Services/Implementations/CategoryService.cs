using OnlinePharmacyPortal.Core.DTOs;
using OnlinePharmacyPortal.Core.Entities;
using OnlinePharmacyPortal.Core.Interfaces;
using OnlinePharmacyPortal.Core.Common;
using OnlinePharmacyPortal.Services.Interfaces;
using Microsoft.Extensions.Logging;

namespace OnlinePharmacyPortal.Services.Implementations
{
    public class CategoryService : ICategoryService
    {
        private readonly IGenericRepository<Category> _categoryRepo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<CategoryService> _logger;

        public CategoryService(IGenericRepository<Category> categoryRepo, IUnitOfWork unitOfWork, ILogger<CategoryService> logger)
        {
            _categoryRepo = categoryRepo;
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<CategoryReadDto> CreateAsync(CategoryCreateDto dto)
        {
            _logger.LogInformation("Creating new category: {CategoryName}", dto.Name);
            
            var category = new Category
            {
                Name = dto.Name,
                Description = dto.Description,
                ImageUrl = dto.ImageUrl,
                CreatedDate = DateTime.UtcNow,
                IsDeleted = false
            };

            await _categoryRepo.AddAsync(category);
            await _unitOfWork.CompleteAsync();
            
            _logger.LogInformation("Category created successfully with ID: {CategoryId}", category.Id);
            return MapToReadDto(category);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var category = await _categoryRepo.GetByIdAsync(id);
            if (category == null) return false;

            category.IsDeleted = true;
            await _unitOfWork.CompleteAsync();
            return true;
        }

        public async Task<IEnumerable<CategoryReadDto>> GetAllAsync()
        {
            var categories = await _categoryRepo.GetAllAsync();
            var activeCategories = categories.Where(c => !c.IsDeleted); // filter out deleted
            return activeCategories.Select(c => MapToReadDto(c));
        }


        public async Task<CategoryReadDto> GetByIdAsync(int id)
        {
            _logger.LogInformation("Fetching category with ID: {CategoryId}", id);
            
            var category = await _categoryRepo.GetByIdAsync(id);
            if (category == null) 
            {
                _logger.LogWarning("Category not found with ID: {CategoryId}", id);
                throw new Exception(Constants.ErrorMessages.CategoryNotFound);
            }
            
            return MapToReadDto(category);
        }

        public async Task<CategoryReadDto> UpdateAsync(int id, CategoryCreateDto dto)
        {
            var category = await _categoryRepo.GetByIdAsync(id);
            if (category == null) throw new Exception(Constants.ErrorMessages.CategoryNotFound);

            category.Name = dto.Name;
            category.Description = dto.Description;
            category.ImageUrl = dto.ImageUrl;

            await _unitOfWork.CompleteAsync();
            return MapToReadDto(category);
        }

        private CategoryReadDto MapToReadDto(Category category) => new()
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description,
            ImageUrl = category.ImageUrl,
            CreatedDate = category.CreatedDate,
            IsDeleted = category.IsDeleted
        };
    }
}
