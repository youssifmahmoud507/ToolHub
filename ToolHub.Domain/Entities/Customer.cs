using System;
using System.Collections.Generic;
using System.Text;

namespace ToolHub.Domain.Entities
{
    public class Customer : BaseEntity
    {
        public string FullName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public ICollection<Rental> Rentals { get; set; } = [];
    }
}
