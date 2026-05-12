using System;
using System.Collections.Generic;
using System.Text;
using warehouse.Domain.Entities;

namespace Warehouse.Application.Interfaces
{
    public interface IItemCategoryRepository : IRepository<ItemCategory>
    {
        Task<ItemCategory?> GetByCodeAsync(string code);
        Task<IEnumerable<ItemCategory>> GetActiveCategoriesAsync();
        Task<bool> CodeExistsAsync(string code, int? excludeId = null);
        Task<ItemCategory?> GetWithItemsAsync(int id);
        Task<int> GetItemsCountAsync(int id);
    }
}
