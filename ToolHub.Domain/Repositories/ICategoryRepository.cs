using System;
using System.Collections.Generic;
using System.Text;
using ToolHub.Domain.Entities;
using ToolHub.Domain.Interfaces;

namespace ToolHub.Domain.Repositories
{
    public interface ICategoryRepository : IGenericRepository<Category>
    {
        Task<IEnumerable<Category>> GetAllWithEquipmentsAsync();
        Task<Category?> GetByIdWithEquipmentsAsync(int id);
        Task<(IEnumerable<Category> Items, int TotalCount)> GetAllWithEquipmentsPagedAsync(int pageNumber, int pageSize);
    }
}
