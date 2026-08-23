using System;
using System.Collections.Generic;
using System.Text;

namespace ToolHub.Domain.Entities
{
    public class Category : BaseEntity
    {
        public string Name { get; set; } = default!;
        public string? Description { get; set; }
        public ICollection<Equipment> Equipments { get; set; } = [];
    }
}
