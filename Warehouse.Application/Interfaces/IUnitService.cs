using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.Unit;

namespace Warehouse.Application.Interfaces
{
    public interface IUnitService
    {
        Task<List<UnitDto>> GetAllAsync();
        Task<UnitDto?> GetByIdAsync(int id);
        Task<UnitDto?> GetByCodeAsync(string code);
        Task<UnitDto> CreateAsync(CreateUnitRequest request);
        Task<UnitDto?> UpdateAsync(int id, UpdateUnitRequest request);
        Task<bool> DeleteAsync(int id);
        Task<bool> DeleteWithValidationAsync(int id);
        Task<bool> CodeExistsAsync(string code, int? excludeId = null);
        Task<int> GetItemsCountAsync(int id);
        Task<bool> IsUsedAsync(int id);
    }
}
