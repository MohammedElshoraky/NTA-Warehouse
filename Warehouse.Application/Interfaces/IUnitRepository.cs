using System;
using System.Collections.Generic;
using System.Text;
using warehouse.Domain.Entities;

namespace Warehouse.Application.Interfaces
{
    public interface IUnitRepository : IRepository<Unit>
    {
        Task<Unit?> GetByCodeAsync(string code);
        Task<bool> CodeExistsAsync(string code, int? excludeId = null);
        Task<Unit?> GetWithItemsAsync(int id);
        Task<int> GetItemsCountAsync(int id);
        Task<bool> IsUsedInItemsAsync(int id);
        Task<bool> IsUsedInStockMovementsAsync(int id);
    }
}
