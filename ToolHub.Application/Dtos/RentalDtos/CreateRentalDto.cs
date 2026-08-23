using System;
using System.Collections.Generic;
using System.Text;

namespace ToolHub.Application.Dtos.RentalDtos
{
    public class CreateRentalDto
    {
        public int CustomerId { get; set; }
        public int EquipmentId { get; set; }
        public DateTime RentalDate { get; set; }
        public DateTime DueDate { get; set; }
    }
}
