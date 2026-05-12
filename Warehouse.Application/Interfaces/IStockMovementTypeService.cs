using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.StockMovementType;

namespace Warehouse.Application.Interfaces
{
    public interface IStockMovementTypeService
    {
        Task<List<StockMovementTypeDto>> GetAllAsync();
        Task<List<StockMovementTypeDto>> GetByDirectionAsync(byte direction);
        Task<StockMovementTypeDto?> GetByIdAsync(int id);
        Task<StockMovementTypeDto?> GetByCodeAsync(string code);
        Task<StockMovementTypeDto> CreateAsync(CreateStockMovementTypeRequest request);
        Task<StockMovementTypeDto?> UpdateAsync(int id, UpdateStockMovementTypeRequest request);
        Task<bool> DeleteAsync(int id);
        Task<bool> DeleteWithValidationAsync(int id);
        Task<bool> CodeExistsAsync(string code, int? excludeId = null);
        Task<int> GetMovementsCountAsync(int id);
        Task<bool> IsDirectionValidAsync(byte direction);
    }
}
