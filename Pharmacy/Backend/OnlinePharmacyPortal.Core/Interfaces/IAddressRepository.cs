using OnlinePharmacyPortal.Core.Entities;

namespace OnlinePharmacyPortal.Core.Interfaces
{
    public interface IAddressRepository : IGenericRepository<Address>
    {
        Task<IEnumerable<Address>> GetByUserIdAsync(int userId);
        Task<Address?> GetDefaultAddressAsync(int userId);
        Task SetDefaultAddressAsync(int userId, int addressId);
    }
}