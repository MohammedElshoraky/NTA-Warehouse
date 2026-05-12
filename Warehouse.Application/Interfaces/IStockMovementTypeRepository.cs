using System;
using System.Collections.Generic;
using System.Text;
using warehouse.Domain.Entities;

namespace Warehouse.Application.Interfaces
{
    public interface IStockMovementTypeRepository : IRepository<StockMovementType>
    {
        Task<StockMovementType?> GetByCodeAsync(string code);
        Task<IEnumerable<StockMovementType>> GetByDirectionAsync(byte direction);
        Task<bool> CodeExistsAsync(string code, int? excludeId = null);
        Task<StockMovementType?> GetWithMovementsAsync(int id);
        Task<int> GetMovementsCountAsync(int id);
        Task ExecuteAsync(int movementTypeId);
    }
}
