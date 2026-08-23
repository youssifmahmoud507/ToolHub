using System;
using System.Collections.Generic;
using System.Text;
using ToolHub.Domain.Entities;
using ToolHub.Domain.Repositories;

namespace ToolHub.Domain.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        ICategoryRepository Categories {  get; }
        ICustomerRepository Customers { get; }
        IEquipmentRepository Equipments { get; }
        IRentalRepository Rentals { get; }
        IUserRepository Users { get; }
        void Dispose();
        Task<int> SaveChangesAsync();
    }
}
