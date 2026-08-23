using FluentAssertions;
using Moq;
using System;
using System.Collections.Generic;
using System.Text;
using ToolHub.Application.Common;
using ToolHub.Application.Services.Implementation;
using ToolHub.Domain.Entities;
using ToolHub.Domain.Enums;
using ToolHub.Domain.Interfaces;

namespace ToolHub.Tests
{
    public class ReturnRentalTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly RentalService _rentalService;

        public ReturnRentalTests()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _rentalService = new RentalService(_unitOfWorkMock.Object);
        }

        [Fact]
        public async Task ReturnRentalAsync_ShouldFail_WhenRentalNotFound()
        {
            _unitOfWorkMock.Setup(u => u.Rentals.GetByIdAsync(It.IsAny<int>()))
                .ReturnsAsync((Rental?)null);

            var result = await _rentalService.ReturnRentalAsync(1);

            result.IsSuccess.Should().BeFalse();
            result.Errors[0].ErrorType.Should().Be(ErrorType.NotFound);
        }

        [Fact]
        public async Task ReturnRentalAsync_ShouldFail_WhenRentalAlreadyReturned()
        {
            var rental = new Rental { Id = 1, Status = RentalStatus.Returned, CustomerId = 1, EquipmentId = 1 };
            _unitOfWorkMock.Setup(u => u.Rentals.GetByIdAsync(1)).ReturnsAsync(rental);

            var result = await _rentalService.ReturnRentalAsync(1);

            result.IsSuccess.Should().BeFalse();
            result.Errors[0].ErrorType.Should().Be(ErrorType.Conflict);
        }

        [Fact]
        public async Task ReturnRentalAsync_ShouldCalculateCorrectTotalCost_ForThreeDayRental()
        {
            // Arrange: a rental that started exactly 3 days ago, with equipment at $10/day
            // Expected: TotalCost should be 3 * 10 = 30
            var rentalDate = DateTime.UtcNow.AddDays(-3);

            var rental = new Rental
            {
                Id = 1,
                CustomerId = 1,
                EquipmentId = 1,
                RentalDate = rentalDate,
                DueDate = rentalDate.AddDays(7),
                Status = RentalStatus.Active
            };

            var equipment = new Equipment { Id = 1, Name = "Drill", DailyRate = 10, IsAvailable = false };
            var customer = new Customer { Id = 1, FullName = "John Doe", Email = "john@example.com" };

            _unitOfWorkMock.Setup(u => u.Rentals.GetByIdAsync(1)).ReturnsAsync(rental);
            _unitOfWorkMock.Setup(u => u.Equipments.GetByIdAsync(1)).ReturnsAsync(equipment);
            _unitOfWorkMock.Setup(u => u.Customers.GetByIdAsync(1)).ReturnsAsync(customer);
            _unitOfWorkMock.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

            var result = await _rentalService.ReturnRentalAsync(1);

            result.IsSuccess.Should().BeTrue();
            result.Value!.TotalCost.Should().Be(30); // 3 days * $10/day
            result.Value.Status.Should().Be("Returned");
        }

        [Fact]
        public async Task ReturnRentalAsync_ShouldChargeMinimumOneDay_ForSameDayReturn()
        {
            // Arrange: rental started "now" (same-day return scenario)
            // Expected: even though days = 0, TotalCost should still reflect at least 1 day
            var rental = new Rental
            {
                Id = 1,
                CustomerId = 1,
                EquipmentId = 1,
                RentalDate = DateTime.UtcNow,
                DueDate = DateTime.UtcNow.AddDays(7),
                Status = RentalStatus.Active
            };

            var equipment = new Equipment { Id = 1, Name = "Drill", DailyRate = 10, IsAvailable = false };
            var customer = new Customer { Id = 1, FullName = "John Doe", Email = "john@example.com" };

            _unitOfWorkMock.Setup(u => u.Rentals.GetByIdAsync(1)).ReturnsAsync(rental);
            _unitOfWorkMock.Setup(u => u.Equipments.GetByIdAsync(1)).ReturnsAsync(equipment);
            _unitOfWorkMock.Setup(u => u.Customers.GetByIdAsync(1)).ReturnsAsync(customer);
            _unitOfWorkMock.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

            var result = await _rentalService.ReturnRentalAsync(1);

            result.IsSuccess.Should().BeTrue();
            result.Value!.TotalCost.Should().Be(10); // minimum 1 day charge, not 0
        }
    }
}
