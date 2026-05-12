using System;
using System.Collections.Generic;
using System.Text;
using warehouse.Domain.Entities;
using Warehouse.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace warehouse.Infrastructure.Persistence.Repositories
{
    public class BuildingRepository : Repository<Building>, IBuildingRepository
    {
        private readonly warehouseDbContext _context;

        public BuildingRepository(warehouseDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Building?> GetByNameEnAsync(string nameEn)
        {
            return await _context.Buildings
                .Where(b => b.NameEn == nameEn && b.DeletedAt == null)
                .FirstOrDefaultAsync();
        }

        public async Task<Building?> GetByNameArAsync(string nameAr)
        {
            return await _context.Buildings
                .Where(b => b.NameAr == nameAr && b.DeletedAt == null)
                .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<Building>> GetActiveBuildingsAsync()
        {
            return await _context.Buildings
                .Where(b => b.Activation == 1 && b.DeletedAt == null)
                .OrderBy(b => b.NameEn)
                .ToListAsync();
        }

        public async Task<bool> NameEnExistsAsync(string nameEn, long? excludeId = null)
        {
            var query = _context.Buildings
                .Where(b => b.NameEn == nameEn && b.DeletedAt == null);

            if (excludeId.HasValue)
            {
                query = query.Where(b => b.Id != excludeId.Value);
            }

            return await query.AnyAsync();
        }

        public async Task<bool> NameArExistsAsync(string nameAr, long? excludeId = null)
        {
            var query = _context.Buildings
                .Where(b => b.NameAr == nameAr && b.DeletedAt == null);

            if (excludeId.HasValue)
            {
                query = query.Where(b => b.Id != excludeId.Value);
            }

            return await query.AnyAsync();
        }

        public async Task<IEnumerable<Building>> GetByUserIdAsync(long userId)
        {
            return await _context.Buildings
                .Where(b => b.UserId == userId && b.DeletedAt == null)
                .OrderByDescending(b => b.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Building>> GetActiveBuildingsByUserIdAsync(long userId)
        {
            return await _context.Buildings
                .Where(b => b.UserId == userId && b.Activation == 1 && b.DeletedAt == null)
                .OrderBy(b => b.NameEn)
                .ToListAsync();
        }

        

        public async Task<bool> HardDeleteAsync(long id)
        {
            var entity = await _context.Buildings
                .FirstOrDefaultAsync(b => b.Id == id);

            if (entity == null) return false;

            _context.Buildings.Remove(entity);
            return true;
        }

        public async Task<IEnumerable<Building>> GetDeletedBuildingsAsync()
        {
            return await _context.Buildings
                .Where(b => b.DeletedAt != null)
                .ToListAsync();
        }

        public async Task<bool> RestoreAsync(long id)
        {
            var entity = await _context.Buildings
                .FirstOrDefaultAsync(b => b.Id == id && b.DeletedAt != null);

            if (entity == null) return false;

            entity.DeletedAt = null;
            _context.Buildings.Update(entity);
            return true;
        }
    }
}
