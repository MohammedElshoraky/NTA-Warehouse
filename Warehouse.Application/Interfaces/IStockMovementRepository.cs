using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using warehouse.Domain.Entities;
using Warehouse.Application.Contracts.StockMovement;

namespace Warehouse.Application.Interfaces
{
    public interface IStockMovementRepository : IRepository<StockMovement>
    {
        Task<StockMovement?> GetByMovementNoAsync(string movementNo);
        Task<StockMovement?> GetWithDetailsAsync(long id);
        Task<IEnumerable<StockMovement>> GetWithDetailsAsync(Expression<Func<StockMovement, bool>> predicate);
        Task<IEnumerable<StockMovement>> GetByDateRangeAsync(DateTime fromDate, DateTime toDate);
        Task<IEnumerable<StockMovement>> GetByWarehouseAsync(int warehouseId, bool? isPosted = null);
        Task<IEnumerable<StockMovement>> GetByItemAsync(int itemId, bool? isPosted = null);
        Task<IEnumerable<StockMovement>> GetByMovementTypeAsync(int movementTypeId, bool? isPosted = null);
        Task<IEnumerable<StockMovement>> GetByFilterAsync(StockMovementFilter filter);
        Task<bool> MovementNoExistsAsync(string movementNo, long? excludeId = null);
        Task<bool> IsMovementPostedAsync(long id);
        Task<int> GetMovementCountAsync(DateTime? fromDate = null, DateTime? toDate = null);
        Task<decimal> GetTotalQuantityAsync(int? itemId = null, int? warehouseId = null, DateTime? fromDate = null, DateTime? toDate = null);
    }
}
