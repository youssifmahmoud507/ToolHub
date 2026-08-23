using System;
using System.Collections.Generic;
using System.Text;
using ToolHub.Domain.Entities;
using ToolHub.Domain.Interfaces;
using ToolHub.Domain.Repositories;
using ToolHub.Infrastructure.Data;

namespace ToolHub.Infrastructure.Repositories
{
    public class UnitOfWork(AppDbContext context) : IUnitOfWork
    {
        private readonly AppDbContext _context = context;
        public ICategoryRepository Categories { get; } = new CategoryRepository(context);
        public ICustomerRepository Customers { get; } = new CustomerRepository(context);
        public IEquipmentRepository Equipments { get; } = new EquipmentRepository(context);
        public IRentalRepository Rentals { get; } = new RentalRepository(context);   // <- changed

        public IUserRepository Users { get; } = new UserRepository(context);

        public void Dispose() => _context.Dispose();
        public async Task<int> SaveChangesAsync() => await _context.SaveChangesAsync();
    }
}
