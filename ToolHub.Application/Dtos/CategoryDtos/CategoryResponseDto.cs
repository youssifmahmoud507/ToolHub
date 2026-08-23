using System;
using System.Collections.Generic;
using System.Text;

namespace ToolHub.Application.Dtos.CategoryDtos
{
    public class CategoryResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string? Description { get; set; }
        public int EquipmentCount { get; set; }

    }
}
