using OnlinePharmacyPortal.Core.Entities;

namespace OnlinePharmacyPortal.Core.Interfaces
{
    public interface IUserRepository : IGenericRepository<User>
    {
        Task<User?> GetByEmailAsync(string email);
    }
}
