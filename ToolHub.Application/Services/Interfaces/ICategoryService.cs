using System;
using System.Collections.Generic;
using System.Text;
using ToolHub.Application.Common;
using ToolHub.Application.Dtos.CategoryDtos;

namespace ToolHub.Application.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<Result<PagedResult<CategoryResponseDto>>> GetAllCategoriesAsync(PaginationParams paginationParams);
        Task<Result<CategoryResponseDto>> GetCategoryByIdAsync(int id);
        Task<Result<CategoryResponseDto>> CreateAsync(CreateCategoryDto dto);
        Task<Result> DeleteAsync(int id);
    }
}
