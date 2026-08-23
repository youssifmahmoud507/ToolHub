using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ToolHub.Application.Common;
using ToolHub.Application.Dtos.CategoryDtos;
using ToolHub.Application.Services.Interfaces;

namespace ToolHub.Api.Controllers
{
    [Authorize]
    public class CategoriesController(ICategoryService categoryService) : BaseApiController
    {
        private readonly ICategoryService _categoryService = categoryService;
        [HttpGet]
        public async Task<IActionResult> GetAllAsync([FromQuery] PaginationParams paginationParams) => HandleResult(await _categoryService.GetAllCategoriesAsync(paginationParams));
        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdAsync(int id) => HandleResult(await _categoryService.GetCategoryByIdAsync(id));
        [HttpPost]
        public async Task<IActionResult> CreateAsync(CreateCategoryDto dto) => HandleResult(await _categoryService.CreateAsync(dto));
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]  // <- only admins can delete
        public async Task<IActionResult> DeleteAsync(int id) => HandleResult(await _categoryService.DeleteAsync(id));
    }
}
