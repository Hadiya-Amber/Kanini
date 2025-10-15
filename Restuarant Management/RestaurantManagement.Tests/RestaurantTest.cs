using Moq;
using Restuarant_Management.DTO;
using Restuarant_Management.Interfaces;
using Restuarant_Management.Models;
using Restuarant_Management.Service;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace RestaurantManagement.Tests
{
    public class RestaurantServiceTests
    {
        private RestaurantService _service;
        private Mock<INamedEntityRepository<Restaurant>> _mockRepo;

        public RestaurantServiceTests()
        {
            // Setup mock repository
            _mockRepo = new Mock<INamedEntityRepository<Restaurant>>();
            _service = new RestaurantService(_mockRepo.Object);
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnAllRestaurants()
        {
            // Arrange
            var restaurants = new List<Restaurant>
            {
                new Restaurant { RestaurantId = 1, RestuarantName = "R1" },
                new Restaurant { RestaurantId = 2, RestuarantName = "R2" }
            };
            _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(restaurants);

            // Act
            var result = await _service.GetAllModelAsync();

            // Assert
            var list = result.ToList();
            Assert.Equal(2, list.Count);

            Assert.Contains(result, r => r.RestuarantName == "R1");

            Assert.Contains(result, r => r.RestuarantName
            == "R2");
            _mockRepo.Verify(r => r.GetAllAsync(), Times.Once);
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnRestaurant_WhenExists()
        {
            // Arrange
            var restaurant = new Restaurant { RestaurantId = 1, RestuarantName = "R1" };
            _mockRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(restaurant);

            // Act
            var result = await _service.GetModelByIdAsync(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("R1", result.RestuarantName);
            _mockRepo.Verify(r => r.GetByIdAsync(1), Times.Once);
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnNull_WhenNotFound()
        {
            // Arrange
            _mockRepo.Setup(r => r.GetByIdAsync(100)).ReturnsAsync((Restaurant)null);

            // Act
            var result = await _service.GetModelByIdAsync(100);

            // Assert
            Assert.Null(result);
            _mockRepo.Verify(r => r.GetByIdAsync(100), Times.Once);
        }

        [Fact]
        public async Task AddAsync_ShouldCallRepositoryAdd()
        {
            // Arrange
            var dto = new RestaurantDTO
            {
                RestuarantName = "New R",
                Location = "City A",
                EstablishedDate = DateTime.Now.AddYears(-5),
                AverageMealPrice = 500m,
                Rating = 4
            };

            _mockRepo.Setup(r => r.AddAsync(It.IsAny<Restaurant>())).Returns(Task.CompletedTask);
            _mockRepo.Setup(r => r.SaveAsync()).Returns(Task.CompletedTask);

            // Act
            await _service.AddAsync(dto);

            // Assert
            _mockRepo.Verify(r => r.AddAsync(It.Is<Restaurant>(r => r.RestuarantName == dto.RestuarantName)), Times.Once);
            _mockRepo.Verify(r => r.SaveAsync(), Times.Once);
        }

    }
}
