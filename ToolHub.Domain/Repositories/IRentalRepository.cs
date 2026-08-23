using System;
using System.Collections.Generic;
using System.Text;
using ToolHub.Domain.Entities;
using ToolHub.Domain.Interfaces;

namespace ToolHub.Domain.Repositories
{
    public interface IRentalRepository : IGenericRepository<Rental>
    {
        //Task<IEnumerable<Rental>>  GetAllWithDetailsAsync();
        Task<(IEnumerable<Rental> Items, int TotalCount)> GetAllWithDetailsPagedAsync(int pageNumber, int pageSize);
        Task<Rental?> GetByIdWithDetailsAsync(int id);
        Task<IEnumerable<Rental>> GetByCustomerIdWithDetailsAsync(int customerId);
        Task<IEnumerable<Rental>> GetOverdueRentalsWithDetailsAsync();
    }
}
