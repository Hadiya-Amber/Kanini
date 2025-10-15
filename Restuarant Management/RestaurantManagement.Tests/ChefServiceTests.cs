using Moq;
using Restuarant_Management.DTO;
using Restuarant_Management.Interfaces;
using Restuarant_Management.Models;
using Restuarant_Management.Service;


namespace RestaurantManagement.Tests
{
    public class ChefServiceTests
    {
        private ChefService _service;
        private Mock<INamedEntityRepository<Chef>> _mockRepo;

        public ChefServiceTests()
        {
            _mockRepo = new Mock<INamedEntityRepository<Chef>>();
            _service = new ChefService(_mockRepo.Object);
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnAllChefs()
        {
            var chefs = new List<Chef>
            {
                new Chef { ChefId = 1, ChefName = "Chef A" },
                new Chef { ChefId = 2, ChefName = "Chef B" }
            };


            _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(chefs);

            var result = await _service.GetAllAsync();

            var list = result.ToList();
            Assert.Equal(2, list.Count);
            Assert.Contains(result, c => c.ChefName == "Chef A");
            Assert.Contains(result, c => c.ChefName == "Chef B");

            _mockRepo.Verify(r => r.GetAllAsync(), Times.Once);
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnChef_WhenExists()
        {
            var chef = new Chef { ChefId = 1, ChefName = "Chef A" };
            _mockRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(chef);

            var result = await _service.GetByIdAsync(1);

            Assert.NotNull(result);
            Assert.Equal("Chef A", result.ChefName);
            _mockRepo.Verify(r => r.GetByIdAsync(1), Times.Once);
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnNull_WhenNotFound()
        {
            _mockRepo.Setup(r => r.GetByIdAsync(100)).ReturnsAsync((Chef)null);

            var result = await _service.GetByIdAsync(100);

            Assert.Null(result);
            _mockRepo.Verify(r => r.GetByIdAsync(100), Times.Once);
        }

        [Fact]
        public async Task AddAsync_ShouldCallRepositoryAdd()
        {
            var dto = new ChefDTO
            {
                ChefName = "New Chef",
                ExperienceYears = 5,
                JoinedDate = DateTime.Now.AddYears(-3),
                Salary = 50000,
                Specialty = "Italian"
            };

            _mockRepo.Setup(r => r.AddAsync(It.IsAny<Chef>())).Returns(Task.CompletedTask);
            _mockRepo.Setup(r => r.SaveAsync()).Returns(Task.CompletedTask);

            await _service.AddAsync(dto);

            _mockRepo.Verify(r => r.AddAsync(It.Is<Chef>(c => c.ChefName == dto.ChefName)), Times.Once);
            _mockRepo.Verify(r => r.SaveAsync(), Times.Once);
        }

    }
}
