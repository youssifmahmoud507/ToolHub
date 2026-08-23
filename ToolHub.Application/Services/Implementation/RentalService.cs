using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Collections.Generic;
using System.Text;
using ToolHub.Application.Common;
using ToolHub.Application.Dtos.RentalDtos;
using ToolHub.Application.Services.Interfaces;
using ToolHub.Domain.Entities;
using ToolHub.Domain.Enums;
using ToolHub.Domain.Interfaces;

namespace ToolHub.Application.Services.Implementation
{
    public class RentalService(IUnitOfWork unitOfWork) : IRentalService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        public async Task<Result<RentalResponseDto>> CreateRentalAsync(CreateRentalDto dto)
        {
            var equipment = await _unitOfWork.Equipments.GetByIdAsync(dto.EquipmentId);
            if (equipment == null)
                return Result<RentalResponseDto>.Fail(Error.NotFound("Equipment.NotFound", "Equipment not found"));
            if (!equipment.IsAvailable)
                return Result<RentalResponseDto>.Fail(Error.Conflict("Equipment.NotAvailable", "Equipment is not available for rental"));
            var customer = await _unitOfWork.Customers.GetByIdAsync(dto.CustomerId);
            if (customer == null)
                return Result<RentalResponseDto>.Fail(Error.NotFound("Customer.NotFound", "Customer not found"));
            //if (dto.DueDate <= dto.RentalDate)
            //    return Result<RentalResponseDto>.Fail(Error.Validation("Rental.InvalidDueDate", "Due date must be after the rental date"));
            var rental = new Rental
            {
                CustomerId = dto.CustomerId,
                EquipmentId = dto.EquipmentId,
                RentalDate = dto.RentalDate,
                DueDate = dto.DueDate,
                Status = RentalStatus.Active,
                CreatedAt = DateTime.UtcNow
            };
            equipment.IsAvailable = false;
            _unitOfWork.Equipments.Update(equipment);
            await _unitOfWork.Rentals.AddAsync(rental);
            await _unitOfWork.SaveChangesAsync();
            var responseDto = new RentalResponseDto
            {
                Id = rental.Id,
                CustomerName = customer.FullName,
                EquipmentName = equipment.Name,
                RentalDate = rental.RentalDate,
                DueDate = rental.DueDate,
                ReturnDate = rental.ReturnDate,
                Status = rental.Status.ToString(),
                TotalCost = rental.TotalCost
            };
            return Result<RentalResponseDto>.Ok(responseDto);
        }
        
        
        
        
        public async Task<Result<PagedResult<RentalResponseDto>>> GetAllAsync(PaginationParams paginationParams)
        {
            var (rentals , totalCount) = await _unitOfWork.Rentals.GetAllWithDetailsPagedAsync(paginationParams.PageNumber, paginationParams.PageSize);
            var responseDtos = rentals.Select(r => new RentalResponseDto
            {
                Id = r.Id,
                CustomerName = r.Customer.FullName,
                EquipmentName = r.Equipment.Name,
                RentalDate = r.RentalDate,
                DueDate = r.DueDate,
                ReturnDate = r.ReturnDate,
                Status = r.Status.ToString(),
                TotalCost = r.TotalCost
            });
            return Result<PagedResult<RentalResponseDto>>.Ok(new PagedResult<RentalResponseDto>
            {
                Items = responseDtos,
                PageNumber = paginationParams.PageNumber,
                PageSize = paginationParams.PageSize,
                TotalCount = totalCount
            });
        }




        public async Task<Result<RentalResponseDto>> ReturnRentalAsync(int rentalId)
        {
            var rental = await _unitOfWork.Rentals.GetByIdAsync(rentalId);
            if (rental == null)
                return Result<RentalResponseDto>.Fail(Error.NotFound("Rental.NotFound", "Rental not found"));
            if (rental.Status != RentalStatus.Active)
                return Result<RentalResponseDto>.Fail(Error.Conflict("Rental.NotActive", "Only active rentals can be returned"));
            var equipment = await _unitOfWork.Equipments.GetByIdAsync(rental.EquipmentId);
            var customer = await _unitOfWork.Customers.GetByIdAsync(rental.CustomerId);
            if (equipment == null || customer == null)
                return Result<RentalResponseDto>.Fail(Error.Failure("Rental.DataInconsistent", "Related equipment or customer no longer exists"));
            rental.ReturnDate = DateTime.UtcNow;
            rental.Status = RentalStatus.Returned;
            var days = (rental.ReturnDate.Value - rental.RentalDate).Days;
            days = Math.Max(days, 1); // minimum 1-day charge, even for same-day returns
            rental.TotalCost = days * equipment.DailyRate;
            equipment.IsAvailable = true;
            _unitOfWork.Rentals.Update(rental);
            _unitOfWork.Equipments.Update(equipment);
            await _unitOfWork.SaveChangesAsync();
            var responseDto = new RentalResponseDto
            { 
                Id = rental.Id,
                CustomerName = customer.FullName,
                EquipmentName = equipment.Name,
                RentalDate = rental.RentalDate,
                DueDate = rental.DueDate,
                ReturnDate = rental.ReturnDate,
                Status = rental.Status.ToString(),
                TotalCost = rental.TotalCost
            };
            return Result<RentalResponseDto>.Ok(responseDto);
        }
        public async Task<Result<RentalResponseDto>> GetByIdAsync(int rentalId)
        {
            var rental = await _unitOfWork.Rentals.GetByIdWithDetailsAsync(rentalId);
            if (rental == null)
                return Result<RentalResponseDto>.Fail(Error.NotFound("Rental.NotFound", "Rental not found"));
            var responseDto = new RentalResponseDto
            {
                Id = rental.Id,
                CustomerName = rental.Customer.FullName,
                EquipmentName = rental.Equipment.Name,
                RentalDate = rental.RentalDate,
                DueDate = rental.DueDate,
                ReturnDate = rental.ReturnDate,
                Status = rental.Status.ToString(),
                TotalCost = rental.TotalCost
            };
            return Result<RentalResponseDto>.Ok(responseDto);
        }
        public async Task<Result<IEnumerable<RentalResponseDto>>> GetByCustomerIdAsync(int customerId)
        {
            var customerExists = await _unitOfWork.Customers.GetByIdAsync(customerId);
            if (customerExists == null)
                return Result<IEnumerable<RentalResponseDto>>.Fail(Error.NotFound("Customer.NotFound", "Customer not found"));
            var rentals = await _unitOfWork.Rentals.GetByCustomerIdWithDetailsAsync(customerId);
            return Result<IEnumerable<RentalResponseDto>>.Ok(rentals.Select(r => new RentalResponseDto
            {
                Id = r.Id,
                CustomerName = r.Customer.FullName,
                EquipmentName = r.Equipment.Name,
                RentalDate = r.RentalDate,
                DueDate = r.DueDate,
                ReturnDate = r.ReturnDate,
                Status = r.Status.ToString(),
                TotalCost = r.TotalCost
            }));
        }
        public async Task<Result<IEnumerable<RentalResponseDto>>> GetOverdueRentalsAsync()
        {
            var rentals = await _unitOfWork.Rentals.GetOverdueRentalsWithDetailsAsync();
            return Result<IEnumerable<RentalResponseDto>>.Ok(rentals.Select(r => new RentalResponseDto
            {
                Id = r.Id,
                CustomerName = r.Customer.FullName,
                EquipmentName = r.Equipment.Name,
                RentalDate = r.RentalDate,
                DueDate = r.DueDate,
                ReturnDate = r.ReturnDate,
                Status = r.Status.ToString(),
                TotalCost = r.TotalCost
            }));
        }

    }
}
