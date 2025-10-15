using OnlinePharmacyPortal.Core.DTOs;
using OnlinePharmacyPortal.Core.Entities;
using OnlinePharmacyPortal.Core.Enums;
using OnlinePharmacyPortal.Core.Interfaces;
using OnlinePharmacyPortal.Infrastructure.Repositories;
using OnlinePharmacyPortal.Services.Interfaces;
using Microsoft.Extensions.Logging;

namespace OnlinePharmacyPortal.Services.Implementations
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IGenericRepository<OrderItem> _orderItemRepo;
        private readonly IPrescriptionService _prescriptionService;
        private readonly ILogger<OrderService> _logger;

        public OrderService(
            IOrderRepository orderRepository,
            IGenericRepository<OrderItem> orderItemRepo,
            IPrescriptionService prescriptionService,
            IUnitOfWork unitOfWork,
            ILogger<OrderService> logger)
        {
            _orderRepository = orderRepository;
            _orderItemRepo = orderItemRepo;
            _unitOfWork = unitOfWork;
            _prescriptionService = prescriptionService;
            _logger = logger;
        }

        // ✅ Get all orders (Admin only)
        public async Task<IEnumerable<OrderReadDto>> GetAllAsync()
        {
            _logger.LogDebug("Getting all orders");
            
            try
            {
                var orders = await _orderRepository.GetAllAsync();
                var activeOrders = orders.Where(o => !o.IsDeleted).OrderByDescending(o => o.CreatedDate);
                
                _logger.LogInformation("Retrieved {OrderCount} active orders", activeOrders.Count());
                return activeOrders.Select(MapToReadDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get all orders: {ErrorMessage}", ex.Message);
                throw;
            }
        }

        // ✅ Get all orders of a specific user
        public async Task<IEnumerable<OrderReadDto>> GetByUserIdAsync(int userId)
        {
            _logger.LogDebug("Getting orders for user: {UserId}", userId);
            
            try
            {
                var orders = await _orderRepository.GetAllAsync();
                var userOrders = orders.Where(o => !o.IsDeleted && o.UserId == userId).OrderByDescending(o => o.CreatedDate);
                
                _logger.LogInformation("Retrieved {OrderCount} orders for user: {UserId}", userOrders.Count(), userId);
                return userOrders.Select(MapToReadDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get orders for user: {UserId}, Error: {ErrorMessage}", userId, ex.Message);
                throw;
            }
        }



        // ✅ Get order by Id (Admin or owner only)
        public async Task<OrderReadDto> GetByIdAsync(int id)
        {
            _logger.LogDebug("Getting order by ID: {OrderId}", id);
            
            try
            {
                var order = await _orderRepository.GetOrderWithItemsAsync(id);
                if (order == null || order.IsDeleted)
                {
                    _logger.LogWarning("Order not found: {OrderId}", id);
                    return null!;
                }
                
                _logger.LogTrace("Order retrieved successfully: {OrderId}", id);
                return MapToReadDto(order);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get order: {OrderId}, Error: {ErrorMessage}", id, ex.Message);
                throw;
            }
        }

        // ✅ Create a new order
        public async Task<OrderReadDto> CreateAsync(OrderCreateDto dto, int userId)
        {
            _logger.LogInformation("Creating order for user: {UserId}, Items count: {ItemCount}, Total estimated: {EstimatedTotal}", 
                userId, dto.Items.Count(), dto.Items.Sum(i => i.Quantity));
            
            try
            {
                // Validate order items
                if (!dto.Items.Any())
                {
                    _logger.LogWarning("Order creation failed - no items provided for user: {UserId}", userId);
                    throw new ArgumentException("Order must contain at least one item");
                }
                
                // Check if prescription is verified to set appropriate initial status
                bool isPrescriptionVerified = false;
                if (dto.PrescriptionId.HasValue)
                {
                    _logger.LogDebug("Checking prescription verification status: {PrescriptionId}", dto.PrescriptionId.Value);
                    isPrescriptionVerified = await IsPrescriptionVerified(dto.PrescriptionId.Value);
                    _logger.LogDebug("Prescription verified: {IsVerified}", isPrescriptionVerified);
                }

                var order = new Order
                {
                    UserId = userId,
                    Status = isPrescriptionVerified ? OrderStatus.Placed : OrderStatus.Verified,
                    TotalAmount = 0m,
                    CreatedDate = DateTime.UtcNow
                };

                _logger.LogDebug("Adding order to repository for user: {UserId}", userId);
                await _orderRepository.AddAsync(order);
                await _unitOfWork.CompleteAsync();

                decimal total = 0m;
                _logger.LogDebug("Processing {ItemCount} order items", dto.Items.Count());
                
                foreach (var itemDto in dto.Items)
                {
                    var price = await GetMedicinePrice(itemDto.MedicineId);
                    var orderItem = new OrderItem
                    {
                        OrderId = order.Id,
                        MedicineId = itemDto.MedicineId,
                        Quantity = itemDto.Quantity,
                        Price = price
                    };
                    
                    var itemTotal = price * itemDto.Quantity;
                    total += itemTotal;
                    
                    _logger.LogTrace("Added order item: MedicineId {MedicineId}, Quantity {Quantity}, Price {Price}, ItemTotal {ItemTotal}", 
                        itemDto.MedicineId, itemDto.Quantity, price, itemTotal);
                    
                    await _orderItemRepo.AddAsync(orderItem);
                }

                order.TotalAmount = total;
                await _unitOfWork.CompleteAsync();

                _logger.LogInformation("Order created successfully: OrderId {OrderId}, UserId {UserId}, Total {Total}, Status {Status}", 
                    order.Id, userId, total, order.Status);
                    
                return await GetByIdAsync(order.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create order for user: {UserId}, Error: {ErrorMessage}", userId, ex.Message);
                throw;
            }
        }

        // ✅ Soft delete order
        public async Task<bool> DeleteAsync(int id)
        {
            _logger.LogInformation("Deleting order: {OrderId}", id);
            
            try
            {
                var order = await _orderRepository.GetByIdAsync(id);
                if (order == null)
                {
                    _logger.LogWarning("Order not found for deletion: {OrderId}", id);
                    return false;
                }
                
                if (order.IsDeleted)
                {
                    _logger.LogWarning("Order already deleted: {OrderId}", id);
                    return false;
                }

                _logger.LogDebug("Soft deleting order: {OrderId}, Status: {Status}", id, order.Status);
                order.IsDeleted = true;
                await _unitOfWork.CompleteAsync();
                
                _logger.LogInformation("Order deleted successfully: {OrderId}", id);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to delete order: {OrderId}, Error: {ErrorMessage}", id, ex.Message);
                throw;
            }
        }

        // ✅ Check prescription status
        public async Task<bool> IsPrescriptionVerified(int prescriptionId)
        {
            var prescription = await _prescriptionService.GetByIdAsync(prescriptionId);
            if (prescription == null) return false;

            return prescription.IsVerified;
        }

        // ✅ Update order status with role rules
        public async Task<(bool Success, string Message)> UpdateOrderStatusAsync(
            int orderId,
            OrderStatus newStatus,
            int userId,
            string role)
        {
            _logger.LogInformation("Updating order status: OrderId {OrderId}, NewStatus {NewStatus}, UserId {UserId}, Role {Role}", 
                orderId, newStatus, userId, role);
            
            try
            {
                var order = await _orderRepository.GetByIdAsync(orderId);
                if (order == null)
                {
                    _logger.LogWarning("Order not found for status update: {OrderId}", orderId);
                    return (false, "Order not found");
                }
                
                var currentStatus = order.Status;
                _logger.LogDebug("Current order status: {CurrentStatus}, Requested status: {NewStatus}", currentStatus, newStatus);

                switch (newStatus)
                {
                    case OrderStatus.Placed:
                        if (role != "Pharmacist")
                        {
                            _logger.LogWarning("Unauthorized status update attempt: OrderId {OrderId}, Role {Role}", orderId, role);
                            return (false, "Only Pharmacist can verify orders");
                        }
                        if (order.Status != OrderStatus.Verified)
                        {
                            _logger.LogWarning("Invalid status transition: OrderId {OrderId}, From {CurrentStatus} to {NewStatus}", 
                                orderId, currentStatus, newStatus);
                            return (false, "Order must be Pending before verification");
                        }
                        break;

                    case OrderStatus.Shipped:
                        if (role != "Admin")
                        {
                            _logger.LogWarning("Unauthorized shipping attempt: OrderId {OrderId}, Role {Role}", orderId, role);
                            return (false, "Only Admin can ship orders");
                        }
                        if (order.Status != OrderStatus.Placed && order.Status != OrderStatus.Verified)
                        {
                            _logger.LogWarning("Invalid shipping transition: OrderId {OrderId}, From {CurrentStatus}", orderId, currentStatus);
                            return (false, "Order must be Placed or Verified before shipping");
                        }
                        break;

                    case OrderStatus.Delivered:
                        if (role != "Admin")
                        {
                            _logger.LogWarning("Unauthorized delivery attempt: OrderId {OrderId}, Role {Role}", orderId, role);
                            return (false, "Only Admin can mark orders as delivered");
                        }
                        if (order.Status != OrderStatus.Shipped && order.Status != OrderStatus.Verified)
                        {
                            _logger.LogWarning("Invalid delivery transition: OrderId {OrderId}, From {CurrentStatus}", orderId, currentStatus);
                            return (false, "Order must be Shipped or Verified before delivery");
                        }
                        break;

                    case OrderStatus.Cancelled:
                        if (role == "Customer" && order.Status != OrderStatus.Placed)
                        {
                            _logger.LogWarning("Customer cancellation denied: OrderId {OrderId}, Status {CurrentStatus}", orderId, currentStatus);
                            return (false, "Customers can only cancel before verification/shipping");
                        }
                        _logger.LogDebug("Cancellation approved: OrderId {OrderId}, Role {Role}", orderId, role);
                        break;

                    default:
                        _logger.LogWarning("Invalid status transition requested: OrderId {OrderId}, Status {NewStatus}", orderId, newStatus);
                        return (false, "Invalid status transition");
                }

                order.Status = newStatus;
                await _unitOfWork.CompleteAsync();

                _logger.LogInformation("Order status updated successfully: OrderId {OrderId}, From {OldStatus} to {NewStatus}, By User {UserId} ({Role})", 
                    orderId, currentStatus, newStatus, userId, role);
                    
                return (true, $"Order {orderId} updated to {newStatus}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to update order status: OrderId {OrderId}, Error: {ErrorMessage}", orderId, ex.Message);
                throw;
            }
        }

        // 🔹 Mapping helper
        private OrderReadDto MapToReadDto(Order order)
        {
            return new OrderReadDto
            {
                Id = order.Id,
                UserId = order.UserId,
                OrderDate = order.CreatedDate,
                TotalAmount = order.TotalAmount,
                Status = (OrderStatus)(int)order.Status, // ← important
                IsDeleted = order.IsDeleted,
                Items = order.Items?.Select(i => new OrderItemReadDto
                {
                    Id = i.Id,
                    MedicineId = i.MedicineId,
                    MedicineName = i.Medicine?.Name,
                    Price = i.Price,
                    Quantity = i.Quantity
                }).ToList()
            };
        }


        // 🔹 Helper: fetch medicine price
        private async Task<decimal> GetMedicinePrice(int medicineId)
        {
            var medicine = await _unitOfWork.MedicineRepository.GetByIdAsync(medicineId);
            if (medicine == null) throw new Exception($"Medicine with ID {medicineId} not found.");
            return medicine.Price;
        }
        public async Task<(bool Success, string Message)> RequestCancellationAsync(int orderId, int userId)
        {
            var order = await _orderRepository.GetByIdAsync(orderId);
            if (order == null || order.IsDeleted)
                return (false, "Order not found");

            if (order.UserId != userId)
                return (false, "You can only request cancellation for your own order");

            if (order.Status != OrderStatus.Placed && order.Status != OrderStatus.Verified)
                return (false, "Order cannot be cancelled at this stage");

            order.Status = OrderStatus.CancellationRequested;
            await _unitOfWork.CompleteAsync();

            return (true, $"Cancellation requested for Order {orderId}");
        }

        public async Task<(bool Success, string Message)> ApproveCancellationAsync(int orderId, int adminId)
        {
            var order = await _orderRepository.GetByIdAsync(orderId);
            if (order == null || order.IsDeleted)
                return (false, "Order not found");

            if (order.Status != OrderStatus.CancellationRequested)
                return (false, "No cancellation request pending for this order");

            order.Status = OrderStatus.Cancelled;
            await _unitOfWork.CompleteAsync();

            return (true, $"Order {orderId} cancelled successfully");
        }

    }
}
