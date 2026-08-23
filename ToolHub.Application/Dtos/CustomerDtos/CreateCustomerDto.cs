using System;
using System.Collections.Generic;
using System.Text;

namespace ToolHub.Application.Dtos.CustomerDtos
{
    public class CreateCustomerDto
    {
        public string FullName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }
    }
}
