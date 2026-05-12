using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using warehouse.Domain.Entities;
using Warehouse.Application.Contracts.StockMovement;
using Warehouse.Application.Interfaces;

namespace warehouse.Infrastructure.Persistence.Repositories
{
    public class StockMovementRepository : Repository<StockMovement>, IStockMovementRepository
    {
        public StockMovementRepository(warehouseDbContext context)
            : base(context)
        {
        }

        public async Task<StockMovement?> GetByMovementNoAsync(string movementNo)
        {
            return await _context.Set<StockMovement>()
                .AsNoTracking()
                .Include(sm => sm.MovementType)
                .Include(sm => sm.FromWarehouse)
                .Include(sm => sm.ToWarehouse)
                .Include(sm => sm.StockMovementLines)
                    .ThenInclude(l => l.Item)
                .Include(sm => sm.StockMovementLines)
                    .ThenInclude(l => l.Unit)
                .FirstOrDefaultAsync(x => x.MovementNo == movementNo);
        }

        public async Task<StockMovement?> GetWithDetailsAsync(long id)
        {
            return await _context.Set<StockMovement>()
                .Include(sm => sm.MovementType)
                .Include(sm => sm.FromWarehouse)
                .Include(sm => sm.ToWarehouse)
                .Include(sm => sm.StockMovementLines)
                    .ThenInclude(l => l.Item)
                .Include(sm => sm.StockMovementLines)
                    .ThenInclude(l => l.Unit)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<IEnumerable<StockMovement>> GetWithDetailsAsync(Expression<Func<StockMovement, bool>> predicate)
        {
            return await _context.Set<StockMovement>()
                .AsNoTracking()
                .Include(sm => sm.MovementType)
                .Include(sm => sm.FromWarehouse)
                .Include(sm => sm.ToWarehouse)
                .Include(sm => sm.StockMovementLines)
                    .ThenInclude(l => l.Item)
                .Include(sm => sm.StockMovementLines)
                    .ThenInclude(l => l.Unit)
                .Where(predicate)
                .ToListAsync();
        }

        public async Task<IEnumerable<StockMovement>> GetByDateRangeAsync(DateTime fromDate, DateTime toDate)
        {
            return await _context.Set<StockMovement>()
                .AsNoTracking()
                .Include(sm => sm.MovementType)
                .Include(sm => sm.FromWarehouse)
                .Include(sm => sm.ToWarehouse)
                .Include(sm => sm.StockMovementLines)
                    .ThenInclude(l => l.Item)
                .Where(sm => sm.MovementDate >= fromDate && sm.MovementDate <= toDate)
                .OrderByDescending(sm => sm.MovementDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<StockMovement>> GetByWarehouseAsync(int warehouseId, bool? isPosted = null)
        {
            var query = _context.Set<StockMovement>()
                .AsNoTracking()
                .Include(sm => sm.MovementType)
                .Include(sm => sm.FromWarehouse)
                .Include(sm => sm.ToWarehouse)
                .Include(sm => sm.StockMovementLines)
                    .ThenInclude(l => l.Item)
                .Where(sm => sm.FromWarehouseId == warehouseId || sm.ToWarehouseId == warehouseId);

            if (isPosted.HasValue)
            {
                query = query.Where(sm => sm.IsPosted == isPosted.Value);
            }

            return await query
                .OrderByDescending(sm => sm.MovementDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<StockMovement>> GetByItemAsync(int itemId, bool? isPosted = null)
        {
            var query = _context.Set<StockMovement>()
                .AsNoTracking()
                .Include(sm => sm.MovementType)
                .Include(sm => sm.FromWarehouse)
                .Include(sm => sm.ToWarehouse)
                .Include(sm => sm.StockMovementLines)
                    .ThenInclude(l => l.Item)
                .Where(sm => sm.StockMovementLines.Any(l => l.ItemId == itemId));

            if (isPosted.HasValue)
            {
                query = query.Where(sm => sm.IsPosted == isPosted.Value);
            }

            return await query
                .OrderByDescending(sm => sm.MovementDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<StockMovement>> GetByMovementTypeAsync(int movementTypeId, bool? isPosted = null)
        {
            var query = _context.Set<StockMovement>()
                .AsNoTracking()
                .Include(sm => sm.MovementType)
                .Include(sm => sm.FromWarehouse)
                .Include(sm => sm.ToWarehouse)
                .Include(sm => sm.StockMovementLines)
                    .ThenInclude(l => l.Item)
                .Where(sm => sm.MovementTypeId == movementTypeId);

            if (isPosted.HasValue)
            {
                query = query.Where(sm => sm.IsPosted == isPosted.Value);
            }

            return await query
                .OrderByDescending(sm => sm.MovementDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<StockMovement>> GetByFilterAsync(StockMovementFilter filter)
        {
            var query = _context.Set<StockMovement>()
                .AsNoTracking()
                .Include(sm => sm.MovementType)
                .Include(sm => sm.FromWarehouse)
                .Include(sm => sm.ToWarehouse)
                .Include(sm => sm.StockMovementLines)
                    .ThenInclude(l => l.Item)
                .AsQueryable();

            if (filter.MovementTypeId.HasValue)
            {
                query = query.Where(sm => sm.MovementTypeId == filter.MovementTypeId.Value);
            }

            if (filter.WarehouseId.HasValue)
            {
                query = query.Where(sm => sm.FromWarehouseId == filter.WarehouseId.Value ||
                                         sm.ToWarehouseId == filter.WarehouseId.Value);
            }

            if (filter.ItemId.HasValue)
            {
                query = query.Where(sm => sm.StockMovementLines.Any(l => l.ItemId == filter.ItemId.Value));
            }

            if (filter.FromDate.HasValue)
            {
                query = query.Where(sm => sm.MovementDate >= filter.FromDate.Value);
            }

            if (filter.ToDate.HasValue)
            {
                query = query.Where(sm => sm.MovementDate <= filter.ToDate.Value);
            }

            if (filter.IsPosted.HasValue)
            {
                query = query.Where(sm => sm.IsPosted == filter.IsPosted.Value);
            }

            if (!string.IsNullOrWhiteSpace(filter.ReferenceNo))
            {
                query = query.Where(sm => sm.ReferenceNo != null && sm.ReferenceNo.Contains(filter.ReferenceNo));
            }

            if (!string.IsNullOrWhiteSpace(filter.MovementNo))
            {
                query = query.Where(sm => sm.MovementNo.Contains(filter.MovementNo));
            }

            return await query
                .OrderByDescending(sm => sm.MovementDate)
                .ThenByDescending(sm => sm.Id)
                .ToListAsync();
        }

        public async Task<bool> MovementNoExistsAsync(string movementNo, long? excludeId = null)
        {
            var query = _context.Set<StockMovement>()
                .Where(x => x.MovementNo == movementNo);

            if (excludeId.HasValue)
            {
                query = query.Where(x => x.Id != excludeId.Value);
            }

            return await query.AnyAsync();
        }

        public async Task<bool> IsMovementPostedAsync(long id)
        {
            return await _context.Set<StockMovement>()
                .Where(x => x.Id == id && x.IsPosted)
                .AnyAsync();
        }

        public async Task<int> GetMovementCountAsync(DateTime? fromDate = null, DateTime? toDate = null)
        {
            var query = _context.Set<StockMovement>().AsQueryable();

            if (fromDate.HasValue)
            {
                query = query.Where(sm => sm.MovementDate >= fromDate.Value);
            }

            if (toDate.HasValue)
            {
                query = query.Where(sm => sm.MovementDate <= toDate.Value);
            }

            return await query.CountAsync();
        }

        public async Task<decimal> GetTotalQuantityAsync(int? itemId = null, int? warehouseId = null, DateTime? fromDate = null, DateTime? toDate = null)
        {
            var query = _context.Set<StockMovementLine>().AsQueryable();

            if (itemId.HasValue)
            {
                query = query.Where(l => l.ItemId == itemId.Value);
            }

            if (warehouseId.HasValue)
            {
                query = query.Where(l => l.StockMovement.FromWarehouseId == warehouseId.Value ||
                                        l.StockMovement.ToWarehouseId == warehouseId.Value);
            }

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

        public new async Task<StockMovement?> GetByIdAsync(int id)
        {
            return await GetWithDetailsAsync(id);
        }

        public new async Task<StockMovement?> GetByIdAsync(long id)
        {
            return await GetWithDetailsAsync(id);
        }

        public new async Task<IEnumerable<StockMovement>> GetAllAsync()
        {
            return await GetWithDetailsAsync(_ => true);
        }

        public new async Task<IEnumerable<StockMovement>> FindAsync(Expression<Func<StockMovement, bool>> predicate)
        {
            return await GetWithDetailsAsync(predicate);
        }
    }
}
