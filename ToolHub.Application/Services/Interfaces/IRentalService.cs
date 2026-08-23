using System;
using System.Collections.Generic;
using System.Text;
using ToolHub.Application.Common;
using ToolHub.Application.Dtos.RentalDtos;

namespace ToolHub.Application.Services.Interfaces
{
    public interface IRentalService
    {
        Task<Result<RentalResponseDto>> CreateRentalAsync(CreateRentalDto dto);
        Task<Result<RentalResponseDto>> ReturnRentalAsync(int rentalId);
        Task<Result<IEnumerable<RentalResponseDto>>> GetOverdueRentalsAsync();
        Task<Result<RentalResponseDto>> GetByIdAsync(int rentalId);
        Task<Result<PagedResult<RentalResponseDto>>> GetAllAsync(PaginationParams paginationParams); 
        Task<Result<IEnumerable<RentalResponseDto>>> GetByCustomerIdAsync(int customerId);

    }
}
