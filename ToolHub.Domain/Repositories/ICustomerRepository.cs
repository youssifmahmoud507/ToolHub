using System;
using System.Collections.Generic;
using System.Text;
using ToolHub.Domain.Entities;
using ToolHub.Domain.Interfaces;

namespace ToolHub.Domain.Repositories
{
    public interface ICustomerRepository : IGenericRepository<Customer>
    {
        Task<bool> EmailExistsAsync(string email);
        Task<(IEnumerable<Customer> Items, int TotalCount)> GetAllPagedAsync(int pageNumber, int pageSize);
    }
}
