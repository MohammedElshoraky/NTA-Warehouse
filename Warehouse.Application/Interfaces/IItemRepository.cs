using System;
using System.Collections.Generic;
using System.Text;
using warehouse.Domain.Entities;

namespace Warehouse.Application.Interfaces
{
    public interface IItemRepository : IRepository<Item>
    {
        Task<Item?> GetByCodeAsync(string code);
        Task<Item?> GetByBarcodeAsync(string barcode);
        Task<IEnumerable<Item>> GetByCategoryAsync(int categoryId);
        Task<IEnumerable<Item>> GetActiveItemsAsync();
        Task<bool> CodeExistsAsync(string code, int? excludeId = null);
        Task<bool> BarcodeExistsAsync(string barcode, int? excludeId = null);
    }
}
