using System;
using System.Collections.Generic;
using System.Text;
using ToolHub.Application.Common;
using ToolHub.Application.Dtos.EquipmentDtos;
using ToolHub.Application.Services.Interfaces;
using ToolHub.Domain.Entities;
using ToolHub.Domain.Interfaces;

namespace ToolHub.Application.Services.Implementation
{
    public class EquipmentService(IUnitOfWork unitOfWork) : IEquipmentService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        public async Task<Result<EquipmentResponseDto>> CreateAsync(CreateEquipmentDto dto)
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(dto.CategoryId);
            if (category == null)
                return Result<EquipmentResponseDto>.Fail(Error.NotFound("Category.NotFound", $"Category with id {dto.CategoryId} not found."));

            if (!string.IsNullOrWhiteSpace(dto.SerialNumber) && await _unitOfWork.Equipments.CheckSerialNumberAsync(dto.SerialNumber))
                return Result<EquipmentResponseDto>.Fail(Error.Conflict("Equipment.SerialNumberConflict", $"Equipment with serial number {dto.SerialNumber} already exists."));

            var equipment = new Equipment
            {
                Name = dto.Name,
                DailyRate = dto.DailyRate,
                SerialNumber = dto.SerialNumber,
                CategoryId = dto.CategoryId,
                CreatedAt = DateTime.UtcNow,
                IsAvailable = true
            };

            await _unitOfWork.Equipments.AddAsync(equipment);
            await _unitOfWork.SaveChangesAsync();

            return Result<EquipmentResponseDto>.Ok(new EquipmentResponseDto
            {
                Id = equipment.Id,
                Name = equipment.Name,
                DailyRate = equipment.DailyRate,
                SerialNumber = equipment.SerialNumber,
                CategoryName = category.Name,
                IsAvailable = equipment.IsAvailable
            });
        }
        public async Task<Result<PagedResult<EquipmentResponseDto>>> GetAllAsync(PaginationParams paginationParams)
        {
            var (equipments, totalCount) = await _unitOfWork.Equipments.GetAllWithCategoryPagedAsync(paginationParams.PageNumber, paginationParams.PageSize);
            var pagedResult = new PagedResult<EquipmentResponseDto>
            {
                Items = equipments.Select(e => new EquipmentResponseDto
                {
                    Id = e.Id,
                    Name = e.Name,
                    DailyRate = e.DailyRate,
                    SerialNumber = e.SerialNumber,
                    CategoryName = e.Category.Name,
                    IsAvailable = e.IsAvailable
                }),
                PageNumber = paginationParams.PageNumber,
                PageSize = paginationParams.PageSize,
                TotalCount = totalCount
            };
            return Result<PagedResult<EquipmentResponseDto>>.Ok(pagedResult);
        }
        public async Task<Result<EquipmentResponseDto>> GetByIdAsync(int id)
        {
            var equipment = await _unitOfWork.Equipments.GetByIdWithCategoryAsync(id);
            if (equipment == null)
                return Result<EquipmentResponseDto>.Fail(Error.NotFound("Equipment.NotFound", $"Equipment with id {id} not found."));
            return Result<EquipmentResponseDto>.Ok(new EquipmentResponseDto
            {
                Id = equipment.Id,
                Name = equipment.Name,
                DailyRate = equipment.DailyRate,
                SerialNumber = equipment.SerialNumber,
                CategoryName = equipment.Category.Name,
                IsAvailable = equipment.IsAvailable
            });
        }
        public async Task<Result> RetireAsync(int id)
        {
            var equipment = await _unitOfWork.Equipments.GetByIdAsync(id);
            if (equipment == null)
                return Result.Fail(Error.NotFound("Equipment.NotFound", $"Equipment with id {id} not found."));

            equipment.IsAvailable = false;
            _unitOfWork.Equipments.Update(equipment);
            await _unitOfWork.SaveChangesAsync();

            return Result.Ok();
        }
    }
}
