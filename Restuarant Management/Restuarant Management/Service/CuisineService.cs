using Restuarant_Management.DTO;
using Restuarant_Management.Interfaces;
using Restuarant_Management.Models;

namespace Restuarant_Management.Service
{
    public class CuisineService
    {
        private readonly INamedEntityRepository<Cuisine> _cuisineRepo;

        public CuisineService(INamedEntityRepository<Cuisine> cuisineRepo)
        {
            _cuisineRepo = cuisineRepo;
        }

        public async Task<IEnumerable<Cuisine>> GetAllAsync()
        {
            var cuisines = await _cuisineRepo.GetAllAsync();

            return cuisines.Select(c => new Cuisine
            {
                CuisineId=c.CuisineId,
                CuisineName = c.CuisineName,
                DishName = c.DishName,
                Price = c.Price,
                ChefId = c.ChefId,
                IsVegetarian = c.IsVegetarian
            });
        }

        public async Task<CuisineDTO?> GetByIdAsync(int id)
        {
            var c = await _cuisineRepo.GetByIdAsync(id);
            if (c == null) return null;

            return new CuisineDTO
            {
                CuisineName = c.CuisineName,
                DishName = c.DishName,
                Price = c.Price,
                ChefId = c.ChefId,
                IsVegetarian = c.IsVegetarian
            };
        }


        // ✅ Use DTO for POST
        public async Task AddAsync(CuisineDTO dto)
        {
            var cuisine = new Cuisine
            {
                CuisineName = dto.CuisineName,
                DishName = dto.DishName,
                Price = dto.Price,
                ChefId = dto.ChefId,
                IsVegetarian = dto.IsVegetarian
            };

            await _cuisineRepo.AddAsync(cuisine);
            await _cuisineRepo.SaveAsync();
        }

        // ✅ Use DTO for PUT
        public async Task UpdateAsync(int id, CuisineDTO dto)
        {
            var cuisine = await _cuisineRepo.GetByIdAsync(id);
            if (cuisine == null) return;

            cuisine.CuisineName = dto.CuisineName;
            cuisine.DishName = dto.DishName;
            cuisine.Price = dto.Price;
            cuisine.ChefId = dto.ChefId;
            cuisine.IsVegetarian = dto.IsVegetarian;

            await _cuisineRepo.UpdateAsync(cuisine);
            await _cuisineRepo.SaveAsync();
        }

        public async Task DeleteAsync(int id)
        {
            await _cuisineRepo.DeleteAsync(id);
            await _cuisineRepo.SaveAsync();
        }

        // ✅ Example Count Method
        public async Task<int> GetCuisineCountAsync()
        {
            return await _cuisineRepo.CountAsync();
        }
    }
}
