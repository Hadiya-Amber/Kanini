using OnlinePharmacyPortal.Core.DTOs;
using OnlinePharmacyPortal.Core.Entities;

namespace OnlinePharmacyPortal.Services.Interfaces
{
    public interface IUserService
    {
        Task<UserReadDto> GetByIdAsync(int id);
        Task<IEnumerable<UserReadDto>> GetAllAsync();
        Task<UserReadDto> CreateAsync(UserCreateDto dto);
        Task<UserReadDto> UpdateAsync(int id, UserCreateDto dto);
        Task<bool> DeleteAsync(int id);
        Task<UserReadDto?> GetByEmailAsync(string email);
        Task<User?> GetEntityByEmailAsync(string email);        // Internal: get entity for login
        Task<UserReadDto> RegisterCustomerAsync(UserRegisterDto dto);
        Task<UserReadDto> RegisterPharmacistAsync(UserCreateDto dto);
        Task<UserReadDto?> LoginAsync(UserLoginDto dto);
        Task<UserReadDto> UpdateProfileAsync(int id, UserProfileUpdateDto dto);
    }
}
