using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using warehouse.Domain.Entities;
using Warehouse.Application.Interfaces;

namespace warehouse.Infrastructure.Persistence.Repositories
{
    public class StockMovementLineRepository : Repository<StockMovementLine>, IStockMovementLineRepository
    {
        public StockMovementLineRepository(warehouseDbContext context)
            : base(context)
        {
        }

        public async Task<IEnumerable<StockMovementLine>> GetByStockMovementIdAsync(long stockMovementId)
        {
            return await _context.Set<StockMovementLine>()
                .AsNoTracking()
                .Include(l => l.Item)
                .Include(l => l.Unit)
                .Where(l => l.StockMovementId == stockMovementId)
                .ToListAsync();
        }

        public async Task<IEnumerable<StockMovementLine>> GetByItemIdAsync(int itemId)
        {
            return await _context.Set<StockMovementLine>()
                .AsNoTracking()
                .Include(l => l.StockMovement)
                .Include(l => l.Item)
                .Include(l => l.Unit)
                .Where(l => l.ItemId == itemId)
                .OrderByDescending(l => l.StockMovement.MovementDate)
                .ToListAsync();
        }

        public async Task<decimal> GetTotalQuantityByItemAsync(int itemId, DateTime? fromDate = null, DateTime? toDate = null)
        {
            var query = _context.Set<StockMovementLine>()
                .Include(l => l.StockMovement)
                .Where(l => l.ItemId == itemId);

            if (fromDate.HasValue)
            {
                query = query.Where(l => l.StockMovement.MovementDate >= fromDate.Value);
            }

            if (toDate.HasValue)
            {
                query = query.Where(l => l.StockMovement.MovementDate <= toDate.Value);
            }

            return await query.SumAsync(l => l.Quantity);
        }

        public async Task DeleteByStockMovementIdAsync(long stockMovementId)
        {
            var lines = await _context.Set<StockMovementLine>()
                .Where(l => l.StockMovementId == stockMovementId)
                .ToListAsync();

            _context.Set<StockMovementLine>().RemoveRange(lines);
        }

        public async Task<bool> HasLinesAsync(long stockMovementId)
        {
            return await _context.Set<StockMovementLine>()
                .AnyAsync(l => l.StockMovementId == stockMovementId);
        }

        public async Task<int> GetLinesCountAsync(long stockMovementId)
        {
            return await _context.Set<StockMovementLine>()
                .CountAsync(l => l.StockMovementId == stockMovementId);
        }

        public new async Task<StockMovementLine?> GetByIdAsync(int id)
        {
            return await _context.Set<StockMovementLine>()
                .Include(l => l.Item)
                .Include(l => l.Unit)
                .Include(l => l.StockMovement)
                .FirstOrDefaultAsync(l => l.Id == id);
        }

        public new async Task<StockMovementLine?> GetByIdAsync(long id)
        {
            return await GetByIdAsync((int)id);
        }

        public new async Task<IEnumerable<StockMovementLine>> GetAllAsync()
        {
            return await _context.Set<StockMovementLine>()
                .AsNoTracking()
                .Include(l => l.Item)
                .Include(l => l.Unit)
                .Include(l => l.StockMovement)
                .ThenInclude(sm => sm.MovementType)
                .ToListAsync();
        }

        public async Task<IEnumerable<StockMovementLine>> GetByWarehouseIdAsync(int warehouseId, DateTime? fromDate = null, DateTime? toDate = null)
        {
            var query = _context.Set<StockMovementLine>()
                .AsNoTracking()
                .Include(l => l.Item)
                .Include(l => l.Unit)
                .Include(l => l.StockMovement)
                .ThenInclude(sm => sm.MovementType)
                .Where(l => l.StockMovement.FromWarehouseId == warehouseId ||
                           l.StockMovement.ToWarehouseId == warehouseId);

            if (fromDate.HasValue)
            {
                query = query.Where(l => l.StockMovement.MovementDate >= fromDate.Value);
            }

            if (toDate.HasValue)
            {
                query = query.Where(l => l.StockMovement.MovementDate <= toDate.Value);
            }

            return await query
                .OrderByDescending(l => l.StockMovement.MovementDate)
                .ThenByDescending(l => l.Id)
                .ToListAsync();
        }

        public async Task<decimal> GetTotalCostByItemAsync(int itemId, DateTime? fromDate = null, DateTime? toDate = null)
        {
            var query = _context.Set<StockMovementLine>()
                .Include(l => l.StockMovement)
                .Where(l => l.ItemId == itemId && l.UnitCost.HasValue);

            if (fromDate.HasValue)
            {
                query = query.Where(l => l.StockMovement.MovementDate >= fromDate.Value);
            }

            if (toDate.HasValue)
            {
                query = query.Where(l => l.StockMovement.MovementDate <= toDate.Value);
            }

            return await query.SumAsync(l => l.Quantity * l.UnitCost.Value);
        }

        public async Task<IEnumerable<StockMovementLine>> GetPostedLinesByItemAsync(int itemId)
        {
            return await _context.Set<StockMovementLine>()
                .AsNoTracking()
                .Include(l => l.StockMovement)
                .Include(l => l.Item)
                .Include(l => l.Unit)
                .Where(l => l.ItemId == itemId && l.StockMovement.IsPosted)
                .OrderByDescending(l => l.StockMovement.MovementDate)
                .ToListAsync();
        }
    }
}
