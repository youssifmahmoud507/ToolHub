using System;
using System.Collections.Generic;
using System.Text;

namespace ToolHub.Application.Dtos.EquipmentDtos
{
    public class EquipmentResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string? SerialNumber { get; set; }
        public decimal DailyRate { get; set; }
        public bool IsAvailable { get; set; } 
        public string CategoryName { get; set; } = default!;
    }
}
