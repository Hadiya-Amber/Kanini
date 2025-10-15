using Microsoft.EntityFrameworkCore;
using OnlinePharmacyPortal.Core.Entities;
using OnlinePharmacyPortal.Infrastructure.Data;

namespace OnlinePharmacyPortal.Infrastructure.Repositories
{
    public class OrderRepository : GenericRepository<Order>, IOrderRepository
    {
        private readonly PharmacyDbContext _context;

        public OrderRepository(PharmacyDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Order?> GetOrderWithItemsAsync(int id)
        {
            return await _context.Orders
                .Include(o => o.Items!)
                    .ThenInclude(i => i.Medicine)
                .FirstOrDefaultAsync(o => o.Id == id && !o.IsDeleted);
        }

        public async Task<IEnumerable<Order>> GetOrdersByUserIdAsync(int userId)
        {
            return await _context.Orders
                .Where(o => o.UserId == userId && !o.IsDeleted)
                .Include(o => o.Items!)
                    .ThenInclude(i => i.Medicine)
                .ToListAsync();
        }
    }
}
