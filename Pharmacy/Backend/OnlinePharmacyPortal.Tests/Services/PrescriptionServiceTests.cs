using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Moq;
using OnlinePharmacyPortal.Core.DTOs;
using OnlinePharmacyPortal.Core.Entities;
using OnlinePharmacyPortal.Core.Enums;
using OnlinePharmacyPortal.Core.Interfaces;
using OnlinePharmacyPortal.Services.Implementations;

namespace OnlinePharmacyPortal.Tests.Services
{
    public class PrescriptionServiceTests
    {
        private readonly Mock<IGenericRepository<Prescription>> _mockRepo;
        private readonly Mock<IUnitOfWork> _mockUoW;
        private readonly PrescriptionService _service;

        public PrescriptionServiceTests()
        {
            _mockRepo = new Mock<IGenericRepository<Prescription>>();
            _mockUoW = new Mock<IUnitOfWork>();

            _service = new PrescriptionService(_mockRepo.Object, _mockUoW.Object);
        }

        [Fact]
        public async Task UploadAsync_ShouldReturnReadDto_WhenFileIsValid()
        {
            // Arrange
            var content = new MemoryStream(System.Text.Encoding.UTF8.GetBytes("Test File"));
            var formFile = new FormFile(content, 0, content.Length, "Data", "test.pdf");

            var dto = new PrescriptionCreateDto
            {
                FileContent = formFile,
                Notes = "Test notes"
            };

            _mockRepo.Setup(r => r.AddAsync(It.IsAny<Prescription>()))
                     .Returns(Task.CompletedTask);

            _mockUoW.Setup(u => u.CompleteAsync())
                    .ReturnsAsync(1); // Task<int> mock

            // Act
            var result = await _service.UploadAsync(dto, userId: 1, userEmail: "user@test.com");

            // Assert
            result.Should().NotBeNull();
            result.FileName.Should().EndWith("test.pdf"); // ✅ robust assertion
            result.Notes.Should().Be("Test notes");

            _mockRepo.Verify(r => r.AddAsync(It.IsAny<Prescription>()), Times.Once);
            _mockUoW.Verify(u => u.CompleteAsync(), Times.Once);
        }


        [Fact]
        public async Task VerifyAsync_ShouldSetStatusToVerified_WhenIsVerifiedTrue()
        {
            // Arrange
            var prescription = new Prescription
            {
                Id = 1,
                Status = PrescriptionStatus.Pending,
                IsDeleted = false
            };

            _mockRepo.Setup(r => r.GetByIdAsync(1))
                     .ReturnsAsync(prescription);

            _mockUoW.Setup(u => u.CompleteAsync())
                    .ReturnsAsync(1); // ✅ Task<int> mock

            // Act
            var result = await _service.VerifyAsync(1, true, pharmacistId: 2, pharmacistName: "Pharma");

            // Assert
            result.IsVerified.Should().BeTrue();
            result.VerifiedByName.Should().Be("Pharma");
            _mockUoW.Verify(u => u.CompleteAsync(), Times.Once);
        }

        [Fact]
        public async Task VerifyAsync_ShouldSetStatusToRejected_WhenIsVerifiedFalse()
        {
            // Arrange
            var prescription = new Prescription
            {
                Id = 1,
                Status = PrescriptionStatus.Pending,
                IsDeleted = false
            };

            _mockRepo.Setup(r => r.GetByIdAsync(1))
                     .ReturnsAsync(prescription);

            _mockUoW.Setup(u => u.CompleteAsync())
                    .ReturnsAsync(1); // ✅ Task<int> mock

            // Act
            var result = await _service.VerifyAsync(1, false, pharmacistId: 2, pharmacistName: "Pharma");

            // Assert
            result.IsVerified.Should().BeFalse();
            result.VerifiedByName.Should().Be("Pharma");
            _mockUoW.Verify(u => u.CompleteAsync(), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_ShouldReturnFalse_WhenPrescriptionIsNullOrDeleted()
        {
            // Arrange
            _mockRepo.Setup(r => r.GetByIdAsync(1))
                     .ReturnsAsync((Prescription?)null);

            // Act
            var result = await _service.DeleteAsync(1);

            // Assert
            result.Should().BeFalse();
        }

        [Fact]
        public async Task DeleteAsync_ShouldReturnTrue_WhenPrescriptionExists()
        {
            // Arrange
            var prescription = new Prescription { Id = 1, IsDeleted = false };

            _mockRepo.Setup(r => r.GetByIdAsync(1))
                     .ReturnsAsync(prescription);

            _mockUoW.Setup(u => u.CompleteAsync())
                    .ReturnsAsync(1); // ✅ Task<int> mock

            // Act
            var result = await _service.DeleteAsync(1);

            // Assert
            result.Should().BeTrue();
            prescription.IsDeleted.Should().BeTrue();
            _mockUoW.Verify(u => u.CompleteAsync(), Times.Once);
        }
    }
}
