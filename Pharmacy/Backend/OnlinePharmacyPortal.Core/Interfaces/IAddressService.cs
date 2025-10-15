using OnlinePharmacyPortal.Core.Entities;

namespace OnlinePharmacyPortal.Core.Interfaces
{
    public interface IAddressService
    {
        Task<IEnumerable<Address>> GetByUserIdAsync(int userId);
        Task<Address> GetByIdAsync(int id);
        Task<Address> CreateAsync(Address address);
        Task<Address> UpdateAsync(Address address);
        Task DeleteAsync(int id);
        Task SetDefaultAsync(int id);
    }
}