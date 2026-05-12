using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using warehouse.Domain.Entities;
using Warehouse.Application.Interfaces;

namespace warehouse.Infrastructure.Persistence.Repositories
{
    public class PlaceRepository : Repository<Place>, IPlaceRepository
    {
        private readonly warehouseDbContext _context;

        public PlaceRepository(warehouseDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Place?> GetByCodeAsync(string code)
        {
            return await _context.Places
                .Include(p => p.Building)
                .Include(p => p.PlaceType)
                .Include(p => p.FloorNumber)
                .Include(p => p.Wing)
                .Where(p => p.Code == code && p.DeletedAt == null)
                .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<Place>> GetByBuildingIdAsync(long buildingId)
        {
            return await _context.Places
                .Include(p => p.Building)
                .Include(p => p.PlaceType)
                .Include(p => p.FloorNumber)
                .Include(p => p.Wing)
                .Where(p => p.BuildingId == buildingId && p.DeletedAt == null)
                .OrderBy(p => p.Code)
                .ToListAsync();
        }

        public async Task<IEnumerable<Place>> GetByPlaceTypeIdAsync(long placeTypeId)
        {
            return await _context.Places
                .Include(p => p.Building)
                .Include(p => p.PlaceType)
                .Include(p => p.FloorNumber)
                .Include(p => p.Wing)
                .Where(p => p.PlaceTypeId == placeTypeId && p.DeletedAt == null)
                .OrderBy(p => p.Code)
                .ToListAsync();
        }

        public async Task<IEnumerable<Place>> GetByFloorNumberIdAsync(long floorNumberId)
        {
            return await _context.Places
                .Include(p => p.Building)
                .Include(p => p.PlaceType)
                .Include(p => p.FloorNumber)
                .Include(p => p.Wing)
                .Where(p => p.FloorNumberId == floorNumberId && p.DeletedAt == null)
                .OrderBy(p => p.Code)
                .ToListAsync();
        }

        public async Task<IEnumerable<Place>> GetByWingIdAsync(long wingId)
        {
            return await _context.Places
                .Include(p => p.Building)
                .Include(p => p.PlaceType)
                .Include(p => p.FloorNumber)
                .Include(p => p.Wing)
                .Where(p => p.WingId == wingId && p.DeletedAt == null)
                .OrderBy(p => p.Code)
                .ToListAsync();
        }

        public async Task<IEnumerable<Place>> GetActivePlacesAsync()
        {
            return await _context.Places
                .Include(p => p.Building)
                .Include(p => p.PlaceType)
                .Include(p => p.FloorNumber)
                .Include(p => p.Wing)
                .Where(p => p.Activation == 1 && p.DeletedAt == null)
                .OrderBy(p => p.Code)
                .ToListAsync();
        }

        public async Task<bool> CodeExistsAsync(string code, long? excludeId = null)
        {
            var query = _context.Places
                .Where(p => p.Code == code && p.DeletedAt == null);

            if (excludeId.HasValue)
            {
                query = query.Where(p => p.Id != excludeId.Value);
            }

            return await query.AnyAsync();
        }

        public async Task<IEnumerable<Place>> GetByUserIdAsync(long userId)
        {
            return await _context.Places
                .Include(p => p.Building)
                .Include(p => p.PlaceType)
                .Include(p => p.FloorNumber)
                .Include(p => p.Wing)
                .Where(p => p.UserId == userId && p.DeletedAt == null)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Place>> GetPlacesWithDetailsAsync()
        {
            return await _context.Places
                .Include(p => p.Building)
                .Include(p => p.PlaceType)
                .Include(p => p.FloorNumber)
                .Include(p => p.Wing)
                .Where(p => p.DeletedAt == null)
                .OrderBy(p => p.Code)
                .ToListAsync();
        }

        public async Task<Place?> GetPlaceWithDetailsByIdAsync(long id)
        {
            return await _context.Places
                .Include(p => p.Building)
                .Include(p => p.PlaceType)
                .Include(p => p.FloorNumber)
                .Include(p => p.Wing)
                .Where(p => p.Id == id && p.DeletedAt == null)
                .FirstOrDefaultAsync();
        }

        
    }
}
