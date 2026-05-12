using System;
using System.Collections.Generic;
using System.Text;
using warehouse.Domain.Entities;
using Warehouse.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace warehouse.Infrastructure.Persistence.Repositories
{
    public class PlaceTypeRepository : Repository<PlaceType>, IPlaceTypeRepository
    {
        private readonly warehouseDbContext _context;

        public PlaceTypeRepository(warehouseDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<PlaceType?> GetByNameEnAsync(string nameEn)
        {
            return await _context.PlaceTypes
                .Where(p => p.NameEn == nameEn && p.DeletedAt == null)
                .FirstOrDefaultAsync();
        }

        public async Task<PlaceType?> GetByNameArAsync(string nameAr)
        {
            return await _context.PlaceTypes
                .Where(p => p.NameAr == nameAr && p.DeletedAt == null)
                .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<PlaceType>> GetActivePlaceTypesAsync()
        {
            return await _context.PlaceTypes
                .Where(p => p.Activation == 1 && p.DeletedAt == null)
                .OrderBy(p => p.NameEn)
                .ToListAsync();
        }

        public async Task<bool> NameEnExistsAsync(string nameEn, int? excludeId = null)
        {
            var query = _context.PlaceTypes
                .Where(p => p.NameEn == nameEn && p.DeletedAt == null);

            if (excludeId.HasValue)
            {
                query = query.Where(p => p.Id != excludeId.Value);
            }

            return await query.AnyAsync();
        }

        public async Task<bool> NameArExistsAsync(string nameAr, int? excludeId = null)
        {
            var query = _context.PlaceTypes
                .Where(p => p.NameAr == nameAr && p.DeletedAt == null);

            if (excludeId.HasValue)
            {
                query = query.Where(p => p.Id != excludeId.Value);
            }

            return await query.AnyAsync();
        }

        public async Task<IEnumerable<PlaceType>> GetByUserIdAsync(int userId)
        {
            return await _context.PlaceTypes
                .Where(p => p.UserId == userId && p.DeletedAt == null)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<PlaceType>> GetActivePlaceTypesByUserIdAsync(int userId)
        {
            return await _context.PlaceTypes
                .Where(p => p.UserId == userId && p.Activation == 1 && p.DeletedAt == null)
                .OrderBy(p => p.NameEn)
                .ToListAsync();
        }

        
        public async Task<bool> HardDeleteAsync(int id)
        {
            var entity = await _context.PlaceTypes
                .FirstOrDefaultAsync(p => p.Id == id);

            if (entity == null) return false;

            _context.PlaceTypes.Remove(entity);
            return true;
        }

        public async Task<IEnumerable<PlaceType>> GetDeletedPlaceTypesAsync()
        {
            return await _context.PlaceTypes
                .Where(p => p.DeletedAt != null)
                .ToListAsync();
        }

        public async Task<bool> RestoreAsync(int id)
        {
            var entity = await _context.PlaceTypes
                .FirstOrDefaultAsync(p => p.Id == id && p.DeletedAt != null);

            if (entity == null) return false;

            entity.DeletedAt = null;
            _context.PlaceTypes.Update(entity);
            return true;
        }
    }
}
