using System;
using System.Collections.Generic;
using System.Text;
using ToolHub.Application.Common;
using ToolHub.Application.Dtos.CustomerDtos;

namespace ToolHub.Application.Services.Interfaces
{
    public interface ICustomerService
    {
        Task<Result<PagedResult<CustomerResponseDto>>> GetAllCustomersAsync(PaginationParams paginationParams);
        Task<Result<CustomerResponseDto>> GetCustomerByIdAsync(int id);
        Task<Result<CustomerResponseDto>> CreateAsync(CreateCustomerDto dto);
    }
}
