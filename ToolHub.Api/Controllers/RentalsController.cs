using Microsoft.AspNetCore.Mvc;
using ToolHub.Application.Common;
using ToolHub.Application.Dtos.RentalDtos;
using ToolHub.Application.Services.Interfaces;
using ToolHub.Domain.Entities;

namespace ToolHub.Api.Controllers
{
    public class RentalsController(IRentalService rentalService) : BaseApiController
    {
        private readonly IRentalService _rentalService = rentalService;
        [HttpPost]
        public async Task<IActionResult> Create(CreateRentalDto rental) => HandleResult(await _rentalService.CreateRentalAsync(rental));
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] PaginationParams paginationParams) => HandleResult(await _rentalService.GetAllAsync(paginationParams));
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id) => HandleResult(await _rentalService.GetByIdAsync(id));
        [HttpGet("customer/{customerId}")]
        public async Task<IActionResult> GetRentalsByCustomer(int customerId) => HandleResult(await _rentalService.GetByCustomerIdAsync(customerId));
        [HttpGet("overdue")]
        public async Task<IActionResult> GetOverdueRentals() => HandleResult(await _rentalService.GetOverdueRentalsAsync());
        [HttpPut("{id}/return")]
        public async Task<IActionResult> ReturnRental(int id) => HandleResult(await _rentalService.ReturnRentalAsync(id));
    }
}
