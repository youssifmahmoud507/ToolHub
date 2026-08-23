using FluentAssertions;
using Moq;
using ToolHub.Application.Common;
using ToolHub.Application.Services.Implementation;
using ToolHub.Domain.Entities;
using ToolHub.Domain.Interfaces;

namespace ToolHub.Tests
{
    public class CategoryDeleteTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly CategoryService _categoryService;

        public CategoryDeleteTests()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _categoryService = new CategoryService(_unitOfWorkMock.Object);
        }

        [Fact]
        public async Task DeleteAsync_ShouldFail_WhenCategoryHasEquipment()
        {
            var category = new Category { Id = 1, Name = "Power Tools" };
            var equipmentList = new List<Equipment>
            {
                new() { Id = 1, Name = "Drill", CategoryId = 1, DailyRate = 10 }
            };

            _unitOfWorkMock.Setup(u => u.Categories.GetByIdAsync(1)).ReturnsAsync(category);
            _unitOfWorkMock.Setup(u => u.Equipments.GetAllAsync()).ReturnsAsync(equipmentList);

            var result = await _categoryService.DeleteAsync(1);

            result.IsSuccess.Should().BeFalse();
            result.Errors[0].ErrorType.Should().Be(ErrorType.Conflict);
        }

        [Fact]
        public async Task DeleteAsync_ShouldSucceed_WhenCategoryHasNoEquipment()
        {
            var category = new Category { Id = 1, Name = "Power Tools" };

            _unitOfWorkMock.Setup(u => u.Categories.GetByIdAsync(1)).ReturnsAsync(category);
            _unitOfWorkMock.Setup(u => u.Equipments.GetAllAsync()).ReturnsAsync(new List<Equipment>());
            _unitOfWorkMock.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

            var result = await _categoryService.DeleteAsync(1);

            result.IsSuccess.Should().BeTrue();
        }
    }
}
