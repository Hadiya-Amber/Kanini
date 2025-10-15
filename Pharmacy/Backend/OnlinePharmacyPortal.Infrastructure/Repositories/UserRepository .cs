using Microsoft.EntityFrameworkCore;
using OnlinePharmacyPortal.Core.Entities;
using OnlinePharmacyPortal.Core.Interfaces;
using OnlinePharmacyPortal.Infrastructure.Data;

namespace OnlinePharmacyPortal.Infrastructure.Repositories
{
    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        private readonly PharmacyDbContext _context;

        public UserRepository(PharmacyDbContext context) : base(context)
        {
            _context = context;
        }

        // Custom method: Get user by email (for login/auth)
        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _context.Users
                .AsNoTracking()            // no tracking for read-only
                .FirstOrDefaultAsync(u => u.Email == email && !u.IsDeleted);
        }
    }
}
