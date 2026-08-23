using Microsoft.EntityFrameworkCore;
using ToolHub.Domain.Entities;
using ToolHub.Domain.Repositories;
using ToolHub.Infrastructure.Data;

namespace ToolHub.Infrastructure.Repositories
{
    public class UserRepository(AppDbContext _context) : GenericRepository<User>(_context), IUserRepository
    {
        public async Task<User?> GetByUsernameAsync(string username)=> await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
        public async Task<bool> UsernameExistsAsync(string username)=> await _context.Users.AnyAsync(u => u.Username == username);
    }
}