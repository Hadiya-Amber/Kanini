using FluentAssertions;
using Moq;
using OnlinePharmacyPortal.Core.DTOs;
using OnlinePharmacyPortal.Core.Entities;
using OnlinePharmacyPortal.Core.Enums;
using OnlinePharmacyPortal.Core.Interfaces;
using OnlinePharmacyPortal.Infrastructure.Repositories;
using OnlinePharmacyPortal.Services.Implementations;

namespace OnlinePharmacyPortal.Tests.Services
{
    public class OrderServiceTests
    {
        private readonly Mock<IOrderRepository> _mockOrderRepo;
        private readonly Mock<IGenericRepository<OrderItem>> _mockOrderItemRepo;
        private readonly Mock<IPrescriptionService> _mockPrescriptionService;
        private readonly Mock<IUnitOfWork> _mockUoW;
        private readonly OrderService _service;

        public OrderServiceTests()
        {
            _mockOrderRepo = new Mock<IOrderRepository>();
            _mockOrderItemRepo = new Mock<IGenericRepository<OrderItem>>();
            _mockPrescriptionService = new Mock<IPrescriptionService>();
            _mockUoW = new Mock<IUnitOfWork>();

            _service = new OrderService(
                _mockOrderRepo.Object,
                _mockOrderItemRepo.Object,
                _mockPrescriptionService.Object,
                _mockUoW.Object
            );
        }

        [Fact]
        public async Task CreateAsync_ShouldCreateOrder_WhenItemsAreValid()
        {
            // Arrange
            var dto = new OrderCreateDto
            {
                Items = new List<OrderItemCreateDto>
                {
                    new() { MedicineId = 1, Quantity = 2 },
                    new() { MedicineId = 2, Quantity = 1 }
                }
            };

            _mockOrderRepo.Setup(r => r.AddAsync(It.IsAny<Order>()))
                .Returns(Task.CompletedTask);

            _mockOrderItemRepo.Setup(r => r.AddAsync(It.IsAny<OrderItem>()))
                .Returns(Task.CompletedTask);

            _mockUoW.Setup(u => u.CompleteAsync())
                .ReturnsAsync(1);

            // Mock medicine prices
            _mockUoW.Setup(u => u.MedicineRepository.GetByIdAsync(1))
                .ReturnsAsync(new Medicine { Id = 1, Price = 10m });
            _mockUoW.Setup(u => u.MedicineRepository.GetByIdAsync(2))
                .ReturnsAsync(new Medicine { Id = 2, Price = 5m });

            _mockOrderRepo.Setup(r => r.GetOrderWithItemsAsync(It.IsAny<int>()))
                .ReturnsAsync(new Order
                {
                    Id = 1,
                    UserId = 1,
                    TotalAmount = 25m,
                    Status = OrderStatus.Placed,
                    Items = new List<OrderItem>
                    {
                        new OrderItem { Id = 1, MedicineId = 1, Quantity = 2, Price = 10m },
                        new OrderItem { Id = 2, MedicineId = 2, Quantity = 1, Price = 5m }
                    }
                });

            // Act
            var result = await _service.CreateAsync(dto, userId: 1);

            // Assert
            result.Should().NotBeNull();
            result.TotalAmount.Should().Be(25m);
            result.Items.Count.Should().Be(2);
            _mockOrderRepo.Verify(r => r.AddAsync(It.IsAny<Order>()), Times.Once);
            _mockOrderItemRepo.Verify(r => r.AddAsync(It.IsAny<OrderItem>()), Times.Exactly(2));
            _mockUoW.Verify(u => u.CompleteAsync(), Times.Exactly(2));
        }

        [Fact]
        public async Task DeleteAsync_ShouldReturnFalse_WhenOrderNotFound()
        {
            _mockOrderRepo.Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync((Order?)null);

            var result = await _service.DeleteAsync(1);

            result.Should().BeFalse();
        }

        [Fact]
        public async Task DeleteAsync_ShouldReturnTrue_WhenOrderExists()
        {
            var order = new Order { Id = 1, IsDeleted = false };
            _mockOrderRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(order);
            _mockUoW.Setup(u => u.CompleteAsync()).ReturnsAsync(1);

            var result = await _service.DeleteAsync(1);

            result.Should().BeTrue();
            order.IsDeleted.Should().BeTrue();
            _mockUoW.Verify(u => u.CompleteAsync(), Times.Once);
        }

        [Fact]
        public async Task IsPrescriptionVerified_ShouldReturnTrue_WhenPrescriptionIsVerified()
        {
            _mockPrescriptionService.Setup(p => p.GetByIdAsync(1))
                .ReturnsAsync(new PrescriptionReadDto { Id = 1, IsVerified = true });

            var result = await _service.IsPrescriptionVerified(1);

            result.Should().BeTrue();
        }

        [Fact]
        public async Task UpdateOrderStatusAsync_ShouldReturnFalse_IfRoleCannotUpdate()
        {
            var order = new Order { Id = 1, Status = OrderStatus.Placed };
            _mockOrderRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(order);

            var (success, message) = await _service.UpdateOrderStatusAsync(1, OrderStatus.Shipped, 2, "Customer");

            success.Should().BeFalse();
            message.Should().Contain("Only Admin or Vendor");
        }

        [Fact]
        public async Task UpdateOrderStatusAsync_ShouldUpdateStatus_WhenRoleAllowed()
        {
            var order = new Order { Id = 1, Status = OrderStatus.Placed };
            _mockOrderRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(order);
            _mockUoW.Setup(u => u.CompleteAsync()).ReturnsAsync(1);

            var (success, message) = await _service.UpdateOrderStatusAsync(1, OrderStatus.Verified, 2, "Pharmacist");

            success.Should().BeTrue();
            order.Status.Should().Be(OrderStatus.Verified);
            message.Should().Contain("updated to Verified");
        }
    }
}
