using Microsoft.AspNetCore.Mvc;
using ToolHub.Application.Common;
using ToolHub.Application.Dtos.CustomerDtos;
using ToolHub.Application.Services.Interfaces;

namespace ToolHub.Api.Controllers
{
    public class CustomersController(ICustomerService customerService) : BaseApiController
    {
        private readonly ICustomerService _customerService = customerService;
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] PaginationParams paginationParams) => HandleResult(await _customerService.GetAllCustomersAsync(paginationParams));
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id) => HandleResult(await _customerService.GetCustomerByIdAsync(id));
        [HttpPost]
        public async Task<IActionResult> Create(CreateCustomerDto dto) => HandleResult(await _customerService.CreateAsync(dto));
    }
}
