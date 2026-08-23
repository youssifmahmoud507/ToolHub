using FluentAssertions;
using Moq;
using System;
using System.Collections.Generic;
using System.Text;
using ToolHub.Application.Common;
using ToolHub.Application.Dtos.RentalDtos;
using ToolHub.Application.Services.Implementation;
using ToolHub.Domain.Entities;
using ToolHub.Domain.Interfaces;

namespace ToolHub.Tests
{
    public class RentalServiceTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly RentalService _rentalService;

        public RentalServiceTests()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _rentalService = new RentalService(_unitOfWorkMock.Object);
        }

        [Fact]
        public async Task CreateRentalAsync_ShouldFail_WhenEquipmentNotFound()
        {
            // Arrange
            _unitOfWorkMock.Setup(u => u.Equipments.GetByIdAsync(It.IsAny<int>()))
                .ReturnsAsync((Equipment?)null);

            var dto = new CreateRentalDto
            {
                EquipmentId = 1,
                CustomerId = 1,
                RentalDate = DateTime.UtcNow,
                DueDate = DateTime.UtcNow.AddDays(3)
            };

            // Act
            var result = await _rentalService.CreateRentalAsync(dto);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Errors[0].ErrorType.Should().Be(ErrorType.NotFound);
        }

        [Fact]
        public async Task CreateRentalAsync_ShouldFail_WhenEquipmentIsUnavailable()
        {
            // Arrange
            var equipment = new Equipment
            {
                Id = 1,
                Name = "Drill",
                DailyRate = 10,
                IsAvailable = false // <- key part of this scenario
            };

            _unitOfWorkMock.Setup(u => u.Equipments.GetByIdAsync(1))
                .ReturnsAsync(equipment);

            var dto = new CreateRentalDto
            {
                EquipmentId = 1,
                CustomerId = 1,
                RentalDate = DateTime.UtcNow,
                DueDate = DateTime.UtcNow.AddDays(3)
            };

            // Act
            var result = await _rentalService.CreateRentalAsync(dto);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Errors[0].ErrorType.Should().Be(ErrorType.Conflict);
        }

        [Fact]
        public async Task CreateRentalAsync_ShouldFail_WhenCustomerNotFound()
        {
            // Arrange
            var equipment = new Equipment { Id = 1, Name = "Drill", DailyRate = 10, IsAvailable = true };

            _unitOfWorkMock.Setup(u => u.Equipments.GetByIdAsync(1)).ReturnsAsync(equipment);
            _unitOfWorkMock.Setup(u => u.Customers.GetByIdAsync(It.IsAny<int>())).ReturnsAsync((Customer?)null);

            var dto = new CreateRentalDto
            {
                EquipmentId = 1,
                CustomerId = 99,
                RentalDate = DateTime.UtcNow,
                DueDate = DateTime.UtcNow.AddDays(3)
            };

            // Act
            var result = await _rentalService.CreateRentalAsync(dto);

            // Assert
            result.IsSuccess.Should().BeFalse();
            result.Errors[0].ErrorType.Should().Be(ErrorType.NotFound);
        }

        [Fact]
        public async Task CreateRentalAsync_ShouldSucceed_WhenEquipmentAndCustomerAreValid()
        {
            // Arrange
            var equipment = new Equipment { Id = 1, Name = "Drill", DailyRate = 10, IsAvailable = true };
            var customer = new Customer { Id = 1, FullName = "John Doe", Email = "john@example.com" };

            _unitOfWorkMock.Setup(u => u.Equipments.GetByIdAsync(1)).ReturnsAsync(equipment);
            _unitOfWorkMock.Setup(u => u.Customers.GetByIdAsync(1)).ReturnsAsync(customer);
            _unitOfWorkMock.Setup(u => u.Rentals.AddAsync(It.IsAny<Rental>())).Returns(Task.CompletedTask);
            _unitOfWorkMock.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

            var dto = new CreateRentalDto
            {
                EquipmentId = 1,
                CustomerId = 1,
                RentalDate = DateTime.UtcNow,
                DueDate = DateTime.UtcNow.AddDays(3)
            };

            // Act
            var result = await _rentalService.CreateRentalAsync(dto);

            // Assert
            result.IsSuccess.Should().BeTrue();
            result.Value!.CustomerName.Should().Be("John Doe");
            result.Value.EquipmentName.Should().Be("Drill");
            result.Value.Status.Should().Be("Active");
        }


    }
}
