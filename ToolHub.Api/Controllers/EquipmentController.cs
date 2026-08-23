using Microsoft.AspNetCore.Mvc;
using ToolHub.Application.Common;
using ToolHub.Application.Dtos.EquipmentDtos;
using ToolHub.Application.Services.Interfaces;

namespace ToolHub.Api.Controllers
{
    public class EquipmentController(IEquipmentService equipmentService) : BaseApiController
    {
        private readonly IEquipmentService _equipmentService = equipmentService;
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] PaginationParams paginationParams) => HandleResult(await _equipmentService.GetAllAsync(paginationParams));
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id) => HandleResult(await _equipmentService.GetByIdAsync(id));
        [HttpPost]
        public async Task<IActionResult> Create(CreateEquipmentDto dto) => HandleResult(await _equipmentService.CreateAsync(dto));
        [HttpPatch("{id}/retire")]
        public async Task<IActionResult> Update(int id) => HandleResult(await _equipmentService.RetireAsync(id));
    }
}
