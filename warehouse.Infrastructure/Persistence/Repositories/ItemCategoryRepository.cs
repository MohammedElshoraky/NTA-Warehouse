using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using warehouse.Domain.Entities;
using Warehouse.Application.Interfaces;

namespace warehouse.Infrastructure.Persistence.Repositories
{
    public class ItemCategoryRepository : Repository<ItemCategory>, IItemCategoryRepository
    {
        public ItemCategoryRepository(warehouseDbContext context)
            : base(context)
        {
        }

        public async Task<ItemCategory?> GetByCodeAsync(string code)
        {
            return await _context.Set<ItemCategory>()
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Code == code);
        }

        public async Task<IEnumerable<ItemCategory>> GetActiveCategoriesAsync()
        {
            return await _context.Set<ItemCategory>()
                .AsNoTracking()
                .Where(x => x.IsActive)
                .ToListAsync();
        }

        public async Task<bool> CodeExistsAsync(string code, int? excludeId = null)
        {
            var query = _context.Set<ItemCategory>()
                .Where(x => x.Code == code);

            if (excludeId.HasValue)
            {
                query = query.Where(x => x.Id != excludeId.Value);
            }

            return await query.AnyAsync();
        }

        public async Task<ItemCategory?> GetWithItemsAsync(int id)
        {
            return await _context.Set<ItemCategory>()
                .Include(c => c.Items)
                .ThenInclude(i => i.Unit)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<int> GetItemsCountAsync(int id)
        {
            return await _context.Set<ItemCategory>()
                .Where(x => x.Id == id)
                .SelectMany(x => x.Items)
                .CountAsync();
        }

        // Override GetByIdAsync لإرجاع عدد الأصناف
        public new async Task<ItemCategory?> GetByIdAsync(int id)
        {
            return await _context.Set<ItemCategory>()
                .Include(c => c.Items)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        // Override GetAllAsync لإرجاع عدد الأصناف
        public new async Task<IEnumerable<ItemCategory>> GetAllAsync()
        {
            return await _context.Set<ItemCategory>()
                .AsNoTracking()
                .Include(c => c.Items)
                .ToListAsync();
        }
    }
}
