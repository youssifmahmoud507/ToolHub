using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using ToolHub.Domain.Entities;
using ToolHub.Domain.Repositories;
using ToolHub.Infrastructure.Data;

namespace ToolHub.Infrastructure.Repositories
{
    public class CategoryRepository(AppDbContext _context) : GenericRepository<Category>(_context), ICategoryRepository
    {
        public async Task<IEnumerable<Category>> GetAllWithEquipmentsAsync()=> await _context.Categories.Include(c => c.Equipments).ToListAsync();
        public async Task<Category?> GetByIdWithEquipmentsAsync(int id) => await _context.Categories.Include(c => c.Equipments).FirstOrDefaultAsync(c => c.Id == id);
        public async Task<(IEnumerable<Category> Items, int TotalCount)> GetAllWithEquipmentsPagedAsync(int pageNumber, int pageSize)
        {
            var query = _context.Categories.Include(c => c.Equipments);
            var totalCount = await query.CountAsync();
            var items = await query.OrderBy(c => c.Name).Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
            return (items, totalCount);
        }
    }
}
