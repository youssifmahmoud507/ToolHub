using System;
using System.Collections.Generic;
using System.Text;
using ToolHub.Domain.Entities;
using ToolHub.Domain.Enums;
using ToolHub.Domain.Interfaces;

namespace ToolHub.Domain.Repositories
{
    public interface IUserRepository : IGenericRepository<User>
    {
        Task<User?> GetByUsernameAsync(string username);
        Task<bool> UsernameExistsAsync(string username);
    }
}
