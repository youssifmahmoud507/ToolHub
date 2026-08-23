namespace ToolHub.Application.Dtos.RentalDtos
{
    public class RentalResponseDto
    {
        public int Id { get; set; }
        public string CustomerName { get; set; } = default!;
        public string EquipmentName { get; set; } = default!;
        public DateTime RentalDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public string Status { get; set; } = default!;
        public decimal? TotalCost { get; set; }
    }
}
