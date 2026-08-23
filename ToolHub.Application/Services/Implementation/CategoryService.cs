using System;
using System.Collections.Generic;
using ToolHub.Application.Common;
using ToolHub.Application.Dtos.CategoryDtos;
using ToolHub.Application.Services.Interfaces;
using ToolHub.Domain.Entities;
using ToolHub.Domain.Interfaces;

namespace ToolHub.Application.Services.Implementation
{
    public class CategoryService(IUnitOfWork unitOfWork) : ICategoryService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        public async Task<Result<CategoryResponseDto>> CreateAsync(CreateCategoryDto dto)
        {
            var category = new Category
            {
                Name = dto.Name,
                Description = dto.Description
            };
            await _unitOfWork.Categories.AddAsync(category);
            await _unitOfWork.SaveChangesAsync();
            return Result<CategoryResponseDto>.Ok(new CategoryResponseDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                EquipmentCount = category.Equipments.Count
            });
        }
        public async Task<Result> DeleteAsync(int id)
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(id);
            if (category == null)
                return Result.Fail(Error.NotFound("Category.NotFound", $"Category with id {id} not found."));
            var equipmentInCategory = await _unitOfWork.Equipments.GetAllAsync();
            if (equipmentInCategory.Any(e => e.CategoryId == id))
                return Result.Fail(Error.Conflict("Category.HasEquipment", "Cannot delete a category that still has equipment assigned to it."));

            _unitOfWork.Categories.Delete(category);
            await _unitOfWork.SaveChangesAsync();
            return Result.Ok();
        }
        public async Task<Result<PagedResult<CategoryResponseDto>>> GetAllCategoriesAsync(PaginationParams paginationParams)
        {
            var (categories, totalCount) = await _unitOfWork.Categories.GetAllWithEquipmentsPagedAsync(paginationParams.PageNumber, paginationParams.PageSize);

            var responseDtos = categories.Select(c => new CategoryResponseDto
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description,
                EquipmentCount = c.Equipments.Count
            });

            return Result<PagedResult<CategoryResponseDto>>.Ok(new PagedResult<CategoryResponseDto>
            {
                Items = responseDtos,
                PageNumber = paginationParams.PageNumber,
                PageSize = paginationParams.PageSize,
                TotalCount = totalCount
            });
        }
        public async Task<Result<CategoryResponseDto>> GetCategoryByIdAsync(int id)
        {
            var category = await _unitOfWork.Categories.GetByIdWithEquipmentsAsync(id);
            if (category == null)
            {
                return Result<CategoryResponseDto>.Fail(Error.NotFound("Category.NotFound", $"Category with id {id} not found."));
            }

            return Result<CategoryResponseDto>.Ok(new CategoryResponseDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                EquipmentCount = category.Equipments.Count
            });
        }

    }
}
