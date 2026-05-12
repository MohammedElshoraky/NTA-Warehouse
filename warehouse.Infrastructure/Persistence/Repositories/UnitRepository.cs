using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using warehouse.Domain.Entities;
using Warehouse.Application.Interfaces;

namespace warehouse.Infrastructure.Persistence.Repositories
{
    public class UnitRepository : Repository<Unit>, IUnitRepository
    {
        public UnitRepository(warehouseDbContext context)
            : base(context)
        {
        }

        public async Task<Unit?> GetByCodeAsync(string code)
        {
            return await _context.Set<Unit>()
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Code == code);
        }

        public async Task<bool> CodeExistsAsync(string code, int? excludeId = null)
        {
            var query = _context.Set<Unit>()
                .Where(x => x.Code == code);

            if (excludeId.HasValue)
            {
                query = query.Where(x => x.Id != excludeId.Value);
            }

            return await query.AnyAsync();
        }

        public async Task<Unit?> GetWithItemsAsync(int id)
        {
            return await _context.Set<Unit>()
                .Include(u => u.Items)
                .Include(u => u.StockMovementLines)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<int> GetItemsCountAsync(int id)
        {
            return await _context.Set<Unit>()
                .Where(x => x.Id == id)
                .SelectMany(x => x.Items)
                .CountAsync();
        }

        public async Task<bool> IsUsedInItemsAsync(int id)
        {
            return await _context.Set<Unit>()
                .Where(x => x.Id == id)
                .SelectMany(x => x.Items)
                .AnyAsync();
        }

        public async Task<bool> IsUsedInStockMovementsAsync(int id)
        {
            return await _context.Set<Unit>()
                .Where(x => x.Id == id)
                .SelectMany(x => x.StockMovementLines)
                .AnyAsync();
        }

        public new async Task<Unit?> GetByIdAsync(int id)
        {
            return await _context.Set<Unit>()
                .Include(u => u.Items)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public new async Task<IEnumerable<Unit>> GetAllAsync()
        {
            return await _context.Set<Unit>()
                .AsNoTracking()
                .Include(u => u.Items)
                .ToListAsync();
        }
    }
}
