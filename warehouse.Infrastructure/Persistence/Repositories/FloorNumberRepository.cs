using System;
using System.Collections.Generic;
using System.Text;
using warehouse.Domain.Entities;
using Warehouse.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace warehouse.Infrastructure.Persistence.Repositories
{
    public class FloorNumberRepository : Repository<FloorNumber>, IFloorNumberRepository
    {
        private readonly warehouseDbContext _context;

        public FloorNumberRepository(warehouseDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<FloorNumber?> GetByNameEnAsync(string nameEn)
        {
            return await _context.FloorNumbers
                .Where(f => f.NameEn == nameEn && f.DeletedAt == null)
                .FirstOrDefaultAsync();
        }

        public async Task<FloorNumber?> GetByNameArAsync(string nameAr)
        {
            return await _context.FloorNumbers
                .Where(f => f.NameAr == nameAr && f.DeletedAt == null)
                .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<FloorNumber>> GetActiveFloorNumbersAsync()
        {
            return await _context.FloorNumbers
                .Where(f => f.Activation == 1 && f.DeletedAt == null)
                .OrderBy(f => f.NameEn)
                .ToListAsync();
        }

        public async Task<bool> NameEnExistsAsync(string nameEn, long? excludeId = null)
        {
            var query = _context.FloorNumbers
                .Where(f => f.NameEn == nameEn && f.DeletedAt == null);

            if (excludeId.HasValue)
            {
                query = query.Where(f => f.Id != excludeId.Value);
            }

            return await query.AnyAsync();
        }

        public async Task<bool> NameArExistsAsync(string nameAr, long? excludeId = null)
        {
            var query = _context.FloorNumbers
                .Where(f => f.NameAr == nameAr && f.DeletedAt == null);

            if (excludeId.HasValue)
            {
                query = query.Where(f => f.Id != excludeId.Value);
            }

            return await query.AnyAsync();
        }

        public async Task<IEnumerable<FloorNumber>> GetByUserIdAsync(long userId)
        {
            return await _context.FloorNumbers
                .Where(f => f.UserId == userId && f.DeletedAt == null)
                .OrderByDescending(f => f.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<FloorNumber>> GetActiveFloorNumbersByUserIdAsync(long userId)
        {
            return await _context.FloorNumbers
                .Where(f => f.UserId == userId && f.Activation == 1 && f.DeletedAt == null)
                .OrderBy(f => f.NameEn)
                .ToListAsync();
        }

        

        public async Task<bool> HardDeleteAsync(long id)
        {
            var entity = await _context.FloorNumbers
                .FirstOrDefaultAsync(f => f.Id == id);

            if (entity == null) return false;

            _context.FloorNumbers.Remove(entity);
            return true;
        }

        public async Task<IEnumerable<FloorNumber>> GetDeletedFloorNumbersAsync()
        {
            return await _context.FloorNumbers
                .Where(f => f.DeletedAt != null)
                .ToListAsync();
        }

        public async Task<bool> RestoreAsync(long id)
        {
            var entity = await _context.FloorNumbers
                .FirstOrDefaultAsync(f => f.Id == id && f.DeletedAt != null);

            if (entity == null) return false;

            entity.DeletedAt = null;
            _context.FloorNumbers.Update(entity);
            return true;
        }
    }
}
