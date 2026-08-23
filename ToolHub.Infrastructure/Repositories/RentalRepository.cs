using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using ToolHub.Domain.Entities;
using ToolHub.Domain.Enums;
using ToolHub.Domain.Interfaces;
using ToolHub.Domain.Repositories;
using ToolHub.Infrastructure.Data;

namespace ToolHub.Infrastructure.Repositories
{
    public class RentalRepository(AppDbContext _context) : GenericRepository<Rental>(_context) , IRentalRepository
    {
        //public  async Task<IEnumerable<Rental>> GetAllWithDetailsAsync() => await _context.Rentals.Include(r => r.Customer).Include(r => r.Equipment).ToListAsync();
        public async Task<Rental?> GetByIdWithDetailsAsync(int id) => await _context.Rentals.Include(r => r.Customer).Include(r => r.Equipment).FirstOrDefaultAsync(r => r.Id == id);
        public async Task<IEnumerable<Rental>> GetByCustomerIdWithDetailsAsync(int customerId) => await _context.Rentals.Include(r => r.Customer).Include(r => r.Equipment).Where(r => r.CustomerId == customerId).ToListAsync();
        public async Task<IEnumerable<Rental>> GetOverdueRentalsWithDetailsAsync() => await _context.Rentals.Include(r => r.Customer).Include(r => r.Equipment).Where(r => r.DueDate < DateTime.UtcNow && r.Status == RentalStatus.Active).ToListAsync();

        public async Task<(IEnumerable<Rental> Items, int TotalCount)> GetAllWithDetailsPagedAsync(int pageNumber, int pageSize)
        {
            var query = _context.Rentals.Include(r => r.Customer).Include(r => r.Equipment);
            var totalCount = await query.CountAsync();
            var items = await query.OrderByDescending(r => r.CreatedAt).Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
            return (items, totalCount);
        }
    }
}
