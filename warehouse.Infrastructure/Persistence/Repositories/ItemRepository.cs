using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using warehouse.Domain.Entities;
using Warehouse.Application.Interfaces;

namespace warehouse.Infrastructure.Persistence.Repositories
{
    public class ItemRepository : Repository<Item>, IItemRepository
    {
        public ItemRepository(warehouseDbContext context)
            : base(context)
        {
        }

        public async Task<Item?> GetByCodeAsync(string code)
        {
            return await _context.Set<Item>()
                .AsNoTracking()
                .Include(i => i.Category)
                .Include(i => i.Unit)
                .FirstOrDefaultAsync(x => x.Code == code);
        }

        public async Task<Item?> GetByBarcodeAsync(string barcode)
        {
            return await _context.Set<Item>()
                .AsNoTracking()
                .Include(i => i.Category)
                .Include(i => i.Unit)
                .FirstOrDefaultAsync(x => x.Barcode == barcode);
        }

        public async Task<IEnumerable<Item>> GetByCategoryAsync(int categoryId)
        {
            return await _context.Set<Item>()
                .AsNoTracking()
                .Include(i => i.Category)
                .Include(i => i.Unit)
                .Where(x => x.CategoryId == categoryId && x.IsActive)
                .ToListAsync();
        }

        public async Task<IEnumerable<Item>> GetActiveItemsAsync()
        {
            return await _context.Set<Item>()
                .AsNoTracking()
                .Include(i => i.Category)
                .Include(i => i.Unit)
                .Where(x => x.IsActive)
                .ToListAsync();
        }

        public async Task<bool> CodeExistsAsync(string code, int? excludeId = null)
        {
            var query = _context.Set<Item>()
                .Where(x => x.Code == code);

            if (excludeId.HasValue)
            {
                query = query.Where(x => x.Id != excludeId.Value);
            }

            return await query.AnyAsync();
        }

        public async Task<bool> BarcodeExistsAsync(string barcode, int? excludeId = null)
        {
            if (string.IsNullOrWhiteSpace(barcode))
                return false;

            var query = _context.Set<Item>()
                .Where(x => x.Barcode == barcode);

            if (excludeId.HasValue)
            {
                query = query.Where(x => x.Id != excludeId.Value);
            }

            return await query.AnyAsync();
        }

        // Override GetByIdAsync لضم العلاقات
        public new async Task<Item?> GetByIdAsync(int id)
        {
            return await _context.Set<Item>()
                .Include(i => i.Category)
                .Include(i => i.Unit)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        // Override GetAllAsync لضم العلاقات
        public new async Task<IEnumerable<Item>> GetAllAsync()
        {
            return await _context.Set<Item>()
                .AsNoTracking()
                .Include(i => i.Category)
                .Include(i => i.Unit)
                .ToListAsync();
        }
    }
}
