using OnlinePharmacyPortal.Core.Entities;
using OnlinePharmacyPortal.Core.Interfaces;
using OnlinePharmacyPortal.Infrastructure.Data;

namespace OnlinePharmacyPortal.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly PharmacyDbContext _context;

        public UnitOfWork(PharmacyDbContext context)
        {
            _context = context;

            // Initialize repositories
            UserRepository = new GenericRepository<User>(_context);
            MedicineRepository = new GenericRepository<Medicine>(_context);
            OrderRepository = new GenericRepository<Order>(_context);
            OrderItemRepository = new GenericRepository<OrderItem>(_context);
        }

        public IGenericRepository<User> UserRepository { get; private set; }
        public IGenericRepository<Medicine> MedicineRepository { get; private set; }
        public IGenericRepository<Order> OrderRepository { get; private set; }
        public IGenericRepository<OrderItem> OrderItemRepository { get; private set; }

        public async Task<int> CompleteAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
