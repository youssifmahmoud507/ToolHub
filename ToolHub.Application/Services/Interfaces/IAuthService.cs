using ToolHub.Application.Common;
using ToolHub.Application.Dtos.AuthDtos;

namespace ToolHub.Application.Services.Interfaces
{
    public interface IAuthService
    {
        Task<Result<AuthResponseDto>> RegisterAsync(RegisterDto dto);
        Task<Result<AuthResponseDto>> LoginAsync(LoginDto dto);
    }
}
