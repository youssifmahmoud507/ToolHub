using FluentAssertions;
using Moq;
using ToolHub.Application.Common;
using ToolHub.Application.Dtos.AuthDtos;
using ToolHub.Application.Services.Implementation;
using ToolHub.Application.Services.Interfaces;
using ToolHub.Domain.Entities;
using ToolHub.Domain.Enums;
using ToolHub.Domain.Interfaces;

namespace ToolHub.Tests
{
    public class AuthServiceTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<ITokenService> _tokenServiceMock;
        private readonly Mock<IPasswordHasher> _passwordHasherMock;
        private readonly AuthService _authService;

        public AuthServiceTests()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _tokenServiceMock = new Mock<ITokenService>();
            _passwordHasherMock = new Mock<IPasswordHasher>();
            _authService = new AuthService(_unitOfWorkMock.Object, _tokenServiceMock.Object, _passwordHasherMock.Object);
        }

        [Fact]
        public async Task LoginAsync_ShouldFail_WhenUsernameDoesNotExist()
        {
            _unitOfWorkMock.Setup(u => u.Users.GetByUsernameAsync(It.IsAny<string>()))
                .ReturnsAsync((User?)null);

            var dto = new LoginDto { Username = "ghost", Password = "whatever" };

            var result = await _authService.LoginAsync(dto);

            result.IsSuccess.Should().BeFalse();
            result.Errors[0].ErrorType.Should().Be(ErrorType.Unauthorized);
        }

        [Fact]
        public async Task LoginAsync_ShouldFail_WhenPasswordIsWrong()
        {
            var user = new User { Id = 1, Username = "yousif", PasswordHash = "hashedvalue", Role = UserRole.Admin };

            _unitOfWorkMock.Setup(u => u.Users.GetByUsernameAsync("yousif")).ReturnsAsync(user);
            _passwordHasherMock.Setup(p => p.Verify(It.IsAny<string>(), It.IsAny<string>())).Returns(false);

            var dto = new LoginDto { Username = "yousif", Password = "wrongpassword" };

            var result = await _authService.LoginAsync(dto);

            result.IsSuccess.Should().BeFalse();
            result.Errors[0].ErrorType.Should().Be(ErrorType.Unauthorized);
        }

        [Fact]
        public async Task LoginAsync_ShouldSucceed_WhenCredentialsAreCorrect()
        {
            var user = new User { Id = 1, Username = "yousif", PasswordHash = "hashedvalue", Role = UserRole.Admin };

            _unitOfWorkMock.Setup(u => u.Users.GetByUsernameAsync("yousif")).ReturnsAsync(user);
            _passwordHasherMock.Setup(p => p.Verify("correctpassword", "hashedvalue")).Returns(true);
            _tokenServiceMock.Setup(t => t.GenerateToken(user)).Returns("fake-jwt-token");

            var dto = new LoginDto { Username = "yousif", Password = "correctpassword" };

            var result = await _authService.LoginAsync(dto);

            result.IsSuccess.Should().BeTrue();
            result.Value!.Token.Should().Be("fake-jwt-token");
            result.Value.Role.Should().Be("Admin");
        }
    }
}
