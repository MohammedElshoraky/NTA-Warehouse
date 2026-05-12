using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.StockMovement;

namespace Warehouse.Application.Interfaces
{
    public interface IStockMovementService
    {
        Task<List<StockMovementDto>> GetAllAsync();
        Task<StockMovementDto?> GetByIdAsync(long id);
        Task<StockMovementDto?> GetByMovementNoAsync(string movementNo);
        Task<List<StockMovementDto>> GetByFilterAsync(StockMovementFilter filter);
        Task<List<StockMovementDto>> GetByDateRangeAsync(DateTime fromDate, DateTime toDate);
        Task<List<StockMovementDto>> GetByWarehouseAsync(int warehouseId, bool? isPosted = null);
        Task<List<StockMovementDto>> GetByItemAsync(int itemId, bool? isPosted = null);
        Task<List<StockMovementDto>> GetByMovementTypeAsync(int movementTypeId, bool? isPosted = null);
        Task<StockMovementDto> CreateAsync(CreateStockMovementRequest request);
        Task<StockMovementDto?> UpdateAsync(long id, UpdateStockMovementRequest request);
        Task<bool> DeleteAsync(long id);
        Task<bool> PostMovementAsync(long id);
        Task<bool> UnpostMovementAsync(long id);
        Task<bool> MovementNoExistsAsync(string movementNo, long? excludeId = null);
        Task<int> GetMovementCountAsync(DateTime? fromDate = null, DateTime? toDate = null);
        Task<decimal> GetTotalQuantityAsync(int? itemId = null, int? warehouseId = null, DateTime? fromDate = null, DateTime? toDate = null);
        Task<bool> IsMovementPostedAsync(long id);
    }
}
