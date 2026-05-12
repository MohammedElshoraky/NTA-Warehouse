using System;
using System.Collections.Generic;
using System.Text;
using warehouse.Domain.Entities;
using Warehouse.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace warehouse.Infrastructure.Persistence.Repositories
{
    public class WingRepository : Repository<Wing>, IWingRepository
    {
        private readonly warehouseDbContext _context;

        public WingRepository(warehouseDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Wing?> GetByNameEnAsync(string nameEn)
        {
            return await _context.Wings
                .Where(w => w.NameEn == nameEn && w.DeletedAt == null)
                .FirstOrDefaultAsync();
        }

        public async Task<Wing?> GetByNameArAsync(string nameAr)
        {
            return await _context.Wings
                .Where(w => w.NameAr == nameAr && w.DeletedAt == null)
                .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<Wing>> GetActiveWingsAsync()
        {
            return await _context.Wings
                .Where(w => w.Activation == 1 && w.DeletedAt == null)
                .OrderBy(w => w.NameEn)
                .ToListAsync();
        }

        public async Task<bool> NameEnExistsAsync(string nameEn, long? excludeId = null)
        {
            var query = _context.Wings
                .Where(w => w.NameEn == nameEn && w.DeletedAt == null);

            if (excludeId.HasValue)
            {
                query = query.Where(w => w.Id != excludeId.Value);
            }

            return await query.AnyAsync();
        }

        public async Task<bool> NameArExistsAsync(string nameAr, long? excludeId = null)
        {
            var query = _context.Wings
                .Where(w => w.NameAr == nameAr && w.DeletedAt == null);

            if (excludeId.HasValue)
            {
                query = query.Where(w => w.Id != excludeId.Value);
            }

            return await query.AnyAsync();
        }

        public async Task<IEnumerable<Wing>> GetByUserIdAsync(long userId)
        {
            return await _context.Wings
                .Where(w => w.UserId == userId && w.DeletedAt == null)
                .OrderByDescending(w => w.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Wing>> GetActiveWingsByUserIdAsync(long userId)
        {
            return await _context.Wings
                .Where(w => w.UserId == userId && w.Activation == 1 && w.DeletedAt == null)
                .OrderBy(w => w.NameEn)
                .ToListAsync();
        }

        // Specific methods for Wing with soft delete
        public async Task<Wing?> GetByIdWithDeletedAsync(long id)
        {
            return await _context.Wings
                .Where(w => w.Id == id)
                .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<Wing>> GetAllWithDeletedAsync()
        {
            return await _context.Wings
                .OrderByDescending(w => w.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Wing>> GetDeletedWingsAsync()
        {
            return await _context.Wings
                .Where(w => w.DeletedAt != null)
                .ToListAsync();
        }

        public async Task<bool> RestoreAsync(long id)
        {
            var entity = await _context.Wings
                .FirstOrDefaultAsync(w => w.Id == id && w.DeletedAt != null);

            if (entity == null) return false;

            entity.DeletedAt = null;
            _context.Wings.Update(entity);
            return true;
        }

        public async Task<bool> HardDeleteAsync(long id)
        {
            var entity = await _context.Wings
                .FirstOrDefaultAsync(w => w.Id == id);

            if (entity == null) return false;

            _context.Wings.Remove(entity);
            return true;
        }
    }
}
