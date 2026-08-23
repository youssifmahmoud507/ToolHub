using System;
using System.Collections.Generic;
using System.Text;

namespace ToolHub.Application.Dtos.CategoryDtos
{
    public class CreateCategoryDto
    {
        public string Name { get; set; } = default!;
        public string? Description { get; set; }
    }
}
