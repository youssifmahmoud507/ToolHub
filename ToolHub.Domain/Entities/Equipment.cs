using System;
using System.Collections.Generic;
using System.Text;

namespace ToolHub.Domain.Entities
{
    public class Equipment : BaseEntity
    {
        public string Name { get; set; } = default!;
        public string? SerialNumber { get; set; }
        public decimal DailyRate { get; set; } 
        public bool IsAvailable { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public int CategoryId { get; set; }
        public Category Category { get; set; }
        public ICollection<Rental> Rentals { get; set; } = [];
    }
}
