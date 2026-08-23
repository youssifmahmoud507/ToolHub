using System;
using System.Collections.Generic;
using System.Text;

namespace ToolHub.Application.Dtos.EquipmentDtos
{
    public class CreateEquipmentDto
    {
        public string Name { get; set; } = default!;
        public string? SerialNumber { get; set; }
        public decimal DailyRate { get; set; }
        public int CategoryId { get; set; }
    }
}
