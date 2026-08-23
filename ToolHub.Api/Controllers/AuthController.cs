using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ToolHub.Application.Dtos.AuthDtos;
using ToolHub.Application.Services.Interfaces;

namespace ToolHub.Api.Controllers
{
    public class AuthController(IAuthService authService) : BaseApiController
    {
        private readonly IAuthService _authService = authService;
        // POST api/auth/register -> HandleResult(await authService.RegisterAsync(dto))
        // POST api/auth/login -> HandleResult(await authService.LoginAsync(dto))
        [HttpPost("register")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Register(RegisterDto dto) => HandleResult(await _authService.RegisterAsync(dto));
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto) => HandleResult(await _authService.LoginAsync(dto));

    }
}
