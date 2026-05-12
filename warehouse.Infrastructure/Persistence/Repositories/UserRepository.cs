using System;
using System.Collections.Generic;
using System.Text;
using warehouse.Domain.Entities;
using Warehouse.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace warehouse.Infrastructure.Persistence.Repositories
{
    public class UserRepository : Repository<User>, IUserRepository
    {
        private readonly warehouseDbContext _context;

        public UserRepository(warehouseDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<User?> GetByUsernameAsync(string username)
        {
            return await _context.Users
                .Where(u => u.UserNmame == username && u.DeletedAt == null)
                .FirstOrDefaultAsync();
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _context.Users
                .Where(u => u.Email == email && u.DeletedAt == null)
                .FirstOrDefaultAsync();
        }

        public async Task<bool> UsernameExistsAsync(string username, int? excludeId = null)
        {
            var query = _context.Users
                .Where(u => u.UserNmame == username && u.DeletedAt == null);

            if (excludeId.HasValue)
            {
                query = query.Where(u => u.Id != excludeId.Value);
            }

            return await query.AnyAsync();
        }

        public async Task<bool> EmailExistsAsync(string email, int? excludeId = null)
        {
            var query = _context.Users
                .Where(u => u.Email == email && u.DeletedAt == null);

            if (excludeId.HasValue)
            {
                query = query.Where(u => u.Id != excludeId.Value);
            }

            return await query.AnyAsync();
        }

        public async Task<User?> GetActiveUserByUsernameAsync(string username)
        {
            return await _context.Users
                .Where(u => u.UserNmame == username && u.Activation == 1 && u.DeletedAt == null)
                .FirstOrDefaultAsync();
        }

        public async Task UpdateLastLoginAsync(int userId)
        {
            var user = await GetByIdAsync(userId);
            if (user != null)
            {
                user.LastLoginAt = DateTime.Now;
                _context.Users.Update(user);
            }
        }

        //public override async Task<User?> GetByIdAsync(int id)
        //{
        //    return await _context.Users
        //        .Where(u => u.Id == id && u.DeletedAt == null)
        //        .FirstOrDefaultAsync();
        //}

        //public override async Task<IEnumerable<User>> GetAllAsync()
        //{
        //    return await _context.Users
        //        .Where(u => u.DeletedAt == null)
        //        .OrderByDescending(u => u.CreatedAt)
        //        .ToListAsync();
        //}
    }
}
