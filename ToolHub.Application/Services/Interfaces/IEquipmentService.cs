using System;
using System.Collections.Generic;
using System.Text;
using ToolHub.Application.Common;
using ToolHub.Application.Dtos.EquipmentDtos;

namespace ToolHub.Application.Services.Interfaces
{
    public interface IEquipmentService
    {
        Task<Result<PagedResult<EquipmentResponseDto>>> GetAllAsync(PaginationParams paginationParams);
        Task<Result<EquipmentResponseDto>> GetByIdAsync(int id);
        Task<Result<EquipmentResponseDto>> CreateAsync(CreateEquipmentDto dto);
        Task<Result> RetireAsync(int id);
    }
}
