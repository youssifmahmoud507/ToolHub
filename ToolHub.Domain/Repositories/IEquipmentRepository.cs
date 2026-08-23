using System;
using System.Collections.Generic;
using System.Text;
using ToolHub.Domain.Entities;
using ToolHub.Domain.Interfaces;

namespace ToolHub.Domain.Repositories
{
    public interface IEquipmentRepository : IGenericRepository<Equipment>
    {
        //Task<IEnumerable<Equipment>> GetAllWithCategoryAsync();
        Task<Equipment?> GetByIdWithCategoryAsync(int id);
        Task<bool> CheckSerialNumberAsync(string serialNumber);
        Task<(IEnumerable<Equipment> Items, int TotalCount)> GetAllWithCategoryPagedAsync(int pageNumber, int pageSize);
    }
}
