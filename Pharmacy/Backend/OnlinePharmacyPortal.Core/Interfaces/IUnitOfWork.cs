using OnlinePharmacyPortal.Core.Entities;

namespace OnlinePharmacyPortal.Core.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IGenericRepository<Medicine> MedicineRepository { get; }
        IGenericRepository<Order> OrderRepository { get; }
        IGenericRepository<OrderItem> OrderItemRepository { get; }

        // ✅ Add UserRepository
        IGenericRepository<User> UserRepository { get; }

        Task<int> CompleteAsync();
    }
}
