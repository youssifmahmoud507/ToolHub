using System;
using System.Collections.Generic;
using System.Text;
using ToolHub.Application.Common;
using ToolHub.Application.Dtos.CustomerDtos;
using ToolHub.Application.Services.Interfaces;
using ToolHub.Domain.Entities;
using ToolHub.Domain.Interfaces;

namespace ToolHub.Application.Services.Implementation
{
    public class CustomerService(IUnitOfWork unitOfWork) : ICustomerService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        public async Task<Result<CustomerResponseDto>> CreateAsync(CreateCustomerDto dto)
        {
            var checkemail = await _unitOfWork.Customers.EmailExistsAsync(dto.Email);
            if (checkemail)
                return Result<CustomerResponseDto>.Fail(Error.Conflict("Customer.EmailExists", "Email already exists"));
            var customer = new Customer
            {
                FullName = dto.FullName,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                Address = dto.Address
            };
            await _unitOfWork.Customers.AddAsync(customer);
            await _unitOfWork.SaveChangesAsync();
            return Result<CustomerResponseDto>.Ok(new CustomerResponseDto
            {
                Id = customer.Id,
                FullName = customer.FullName,
                Email = customer.Email,
                PhoneNumber = customer.PhoneNumber,
                Address = customer.Address,
                CreatedAt = customer.CreatedAt
            });
        }
        public async Task<Result<PagedResult<CustomerResponseDto>>> GetAllCustomersAsync(PaginationParams paginationParams)
        {
            var (customers, totalCount) = await _unitOfWork.Customers.GetAllPagedAsync(paginationParams.PageNumber, paginationParams.PageSize);

            var responseDtos = customers.Select(c => new CustomerResponseDto
            {
                Id = c.Id,
                FullName = c.FullName,
                Email = c.Email,
                PhoneNumber = c.PhoneNumber,
                Address = c.Address,
                CreatedAt = c.CreatedAt
            });

            return Result<PagedResult<CustomerResponseDto>>.Ok(new PagedResult<CustomerResponseDto>
            {
                Items = responseDtos,
                PageNumber = paginationParams.PageNumber,
                PageSize = paginationParams.PageSize,
                TotalCount = totalCount
            });
        }
        public async Task<Result<CustomerResponseDto>> GetCustomerByIdAsync(int id)
        {
            var customer = await _unitOfWork.Customers.GetByIdAsync(id);
            if (customer == null)
                return Result<CustomerResponseDto>.Fail(Error.NotFound("Customer.NotFound", "Customer not found"));
            return Result<CustomerResponseDto>.Ok(new CustomerResponseDto
            {
                Id = customer.Id,
                FullName = customer.FullName,
                Email = customer.Email,
                PhoneNumber = customer.PhoneNumber,
                Address = customer.Address,
                CreatedAt = customer.CreatedAt
            });
        }
    }
}
