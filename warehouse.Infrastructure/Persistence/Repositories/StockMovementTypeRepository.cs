using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using warehouse.Domain.Entities;
using Warehouse.Application.Interfaces;

namespace warehouse.Infrastructure.Persistence.Repositories
{
    public class StockMovementTypeRepository : Repository<StockMovementType>, IStockMovementTypeRepository
    {
        public StockMovementTypeRepository(warehouseDbContext context)
            : base(context)
        {
        }

        public async Task<StockMovementType?> GetByCodeAsync(string code)
        {
            return await _context.Set<StockMovementType>()
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Code == code);
        }

        public async Task<IEnumerable<StockMovementType>> GetByDirectionAsync(byte direction)
        {
            return await _context.Set<StockMovementType>()
                .AsNoTracking()
                .Where(x => x.Direction == direction)
                .ToListAsync();
        }

        public async Task<bool> CodeExistsAsync(string code, int? excludeId = null)
        {
            var query = _context.Set<StockMovementType>()
                .Where(x => x.Code == code);

            if (excludeId.HasValue)
            {
                query = query.Where(x => x.Id != excludeId.Value);
            }

            return await query.AnyAsync();
        }

        public async Task<StockMovementType?> GetWithMovementsAsync(int id)
        {
            return await _context.Set<StockMovementType>()
                .Include(t => t.StockMovements)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<int> GetMovementsCountAsync(int id)
        {
            return await _context.Set<StockMovementType>()
                .Where(x => x.Id == id)
                .SelectMany(x => x.StockMovements)
                .CountAsync();
        }

        public new async Task<StockMovementType?> GetByIdAsync(int id)
        {
            return await _context.Set<StockMovementType>()
                .Include(t => t.StockMovements)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public new async Task<IEnumerable<StockMovementType>> GetAllAsync()
        {
            return await _context.Set<StockMovementType>()
                .AsNoTracking()
                .Include(t => t.StockMovements)
                .ToListAsync();
        }

        public async Task ExecuteAsync(int movementTypeId)
        {
            var movementType = await GetByIdAsync(movementTypeId);
            if (movementType == null)
            {
                throw new InvalidOperationException($"Stock movement type with ID {movementTypeId} not found.");
            }

            if (movementType.StockMovements != null && movementType.StockMovements.Any())
            {
                throw new InvalidOperationException($"Cannot execute operation on movement type with associated movements.");
            }
        }
    }
}
