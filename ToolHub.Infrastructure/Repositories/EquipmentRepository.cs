using Microsoft.EntityFrameworkCore;
using ToolHub.Domain.Entities;
using ToolHub.Domain.Repositories;
using ToolHub.Infrastructure.Data;

namespace ToolHub.Infrastructure.Repositories
{
    public class EquipmentRepository(AppDbContext _context) : GenericRepository<Equipment>(_context), IEquipmentRepository
    {
        //public async Task<IEnumerable<Equipment>> GetAllWithCategoryAsync() => await _context.Equipments.Include(e => e.Category).ToListAsync();
        public async Task<Equipment?> GetByIdWithCategoryAsync(int id) => await _context.Equipments.Include(e => e.Category).FirstOrDefaultAsync(e => e.Id == id);
        public async Task<bool> CheckSerialNumberAsync(string serialNumber) => await _context.Equipments.AnyAsync(e => e.SerialNumber == serialNumber);



        public async Task<(IEnumerable<Equipment> Items, int TotalCount)> GetAllWithCategoryPagedAsync(int pageNumber, int pageSize)
        {
            var query = _context.Equipments.Include(e => e.Category);
            var totalCount = await query.CountAsync();
            var items = await query.OrderByDescending(r => r.CreatedAt).Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
            return (items, totalCount);
        }
    }
}