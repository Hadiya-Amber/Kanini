using OnlinePharmacyPortal.Core.DTOs;
using OnlinePharmacyPortal.Core.Enums;

namespace OnlinePharmacyPortal.Services.Interfaces
{
    public interface IOrderService
    {
        Task<IEnumerable<OrderReadDto>> GetAllAsync();
        Task<OrderReadDto> GetByIdAsync(int id);

        // ✅ New: fetch orders for a specific user
        Task<IEnumerable<OrderReadDto>> GetByUserIdAsync(int userId);

        Task<OrderReadDto> CreateAsync(OrderCreateDto dto, int userId);
        Task<bool> DeleteAsync(int id); // soft delete

        Task<bool> IsPrescriptionVerified(int prescriptionId);

        Task<(bool Success, string Message)> UpdateOrderStatusAsync(
            int orderId,
            OrderStatus newStatus,
            int userId,
            string role
        );
        Task<(bool Success, string Message)> RequestCancellationAsync(int orderId, int userId);
        Task<(bool Success, string Message)> ApproveCancellationAsync(int orderId, int adminId);

    }
}
