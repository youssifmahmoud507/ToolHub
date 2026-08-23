using Microsoft.EntityFrameworkCore;
using ToolHub.Domain.Entities;
using ToolHub.Domain.Repositories;
using ToolHub.Infrastructure.Data;

namespace ToolHub.Infrastructure.Repositories
{
    public class CustomerRepository(AppDbContext _context) : GenericRepository<Customer>(_context), ICustomerRepository
    {
        public async Task<bool> EmailExistsAsync(string email) => await _context.Customers.AnyAsync(c => c.Email == email);
        public async Task<(IEnumerable<Customer> Items, int TotalCount)> GetAllPagedAsync(int pageNumber, int pageSize)
        {
            var query = _context.Customers.AsQueryable();
            var totalCount = await query.CountAsync();
            var items = await query.OrderByDescending(c => c.CreatedAt).Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
            return (items, totalCount);
        }
    }
}