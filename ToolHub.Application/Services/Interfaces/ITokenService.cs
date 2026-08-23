using ToolHub.Domain.Entities;

namespace ToolHub.Application.Services.Interfaces
{
    public interface ITokenService
    {
        string GenerateToken(User user);
    }
}
