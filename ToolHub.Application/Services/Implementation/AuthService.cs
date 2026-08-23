using System;
using System.Collections.Generic;
using System.Text;
using ToolHub.Application.Common;
using ToolHub.Application.Dtos.AuthDtos;
using ToolHub.Application.Services.Interfaces;
using ToolHub.Domain.Entities;
using ToolHub.Domain.Interfaces;

namespace ToolHub.Application.Services.Implementation
{
    public class AuthService(IUnitOfWork unitOfWork , ITokenService tokenService , IPasswordHasher passwordHasher) : IAuthService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly ITokenService _tokenService = tokenService;
        private readonly IPasswordHasher _passwordHasher = passwordHasher;

        public async Task<Result<AuthResponseDto>> LoginAsync(LoginDto dto)
        {
            var user = await _unitOfWork.Users.GetByUsernameAsync(dto.Username);
            if (user == null)
                return Result<AuthResponseDto>.Fail(Error.Unauthorized("User.InvalidCredentials", "Invalid username or password"));

            var passwordValid = _passwordHasher.Verify(dto.Password, user.PasswordHash);
            if (!passwordValid)
                return Result<AuthResponseDto>.Fail(Error.Unauthorized("User.InvalidCredentials", "Invalid username or password"));

            return Result<AuthResponseDto>.Ok(new AuthResponseDto
            {
                Username = user.Username,
                Role = user.Role.ToString(),
                Token = _tokenService.GenerateToken(user)
            });
        }
        public async Task<Result<AuthResponseDto>> RegisterAsync(RegisterDto dto)
        {
            var checkusername = await _unitOfWork.Users.UsernameExistsAsync(dto.Username);
            if (checkusername)
                return Result<AuthResponseDto>.Fail(Error.Conflict("User.UsernameExists", "Username already exists"));
            var user = new User
            {
                Username = dto.Username,
                PasswordHash = dto.Password,
                Role = dto.Role
            };
            await _unitOfWork.Users.AddAsync(user);
            await _unitOfWork.SaveChangesAsync();
            return Result<AuthResponseDto>.Ok(new AuthResponseDto
            {
                Username=dto.Username,
                Token= _tokenService.GenerateToken(user),
                Role = user.Role.ToString()
            });
        }
    }
}
