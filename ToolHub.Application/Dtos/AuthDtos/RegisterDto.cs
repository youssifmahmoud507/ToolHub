using System;
using System.Collections.Generic;
using System.Text;
using ToolHub.Domain.Enums;

namespace ToolHub.Application.Dtos.AuthDtos
{
    public class RegisterDto
    {
        public string Username { get; set; } = default!;
        public string Password { get; set; } = default!;
        public UserRole Role { get; set; }
    }
}
