using System;
using System.Collections.Generic;
using System.Text;
using warehouse.Domain.Entities;

namespace Warehouse.Application.Interfaces
{
    public interface IStockMovementLineRepository : IRepository<StockMovementLine>
    {
        Task<IEnumerable<StockMovementLine>> GetByStockMovementIdAsync(long stockMovementId);
        Task<IEnumerable<StockMovementLine>> GetByItemIdAsync(int itemId);
        Task<decimal> GetTotalQuantityByItemAsync(int itemId, DateTime? fromDate = null, DateTime? toDate = null);
        Task DeleteByStockMovementIdAsync(long stockMovementId);
        Task<bool> HasLinesAsync(long stockMovementId);
        Task<int> GetLinesCountAsync(long stockMovementId);
    }
}
