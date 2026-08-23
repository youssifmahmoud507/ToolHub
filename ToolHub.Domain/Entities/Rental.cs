using System;
using System.Collections.Generic;
using System.Text;
using ToolHub.Domain.Enums;

namespace ToolHub.Domain.Entities
{
    public class Rental : BaseEntity
    {
        public DateTime RentalDate { get; set; } 
        public DateTime DueDate { get; set; } 
        public DateTime? ReturnDate { get; set; }
        public RentalStatus Status { get; set; } 
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public decimal? TotalCost { get; set; }
        public int EquipmentId { get; set; }
        public Equipment Equipment { get; set; }
        public int CustomerId { get; set; }
        public Customer Customer { get; set; }
    }
}
