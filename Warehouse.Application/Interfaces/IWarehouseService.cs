using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.Warehouse;

namespace Warehouse.Application.Interfaces
{
    public interface IWarehouseService
    {
        Task<List<WarehouseDto>> GetAllAsync();
        Task<WarehouseDto?> GetByIdAsync(int id);
        Task<WarehouseDto?> GetByCodeAsync(string code);
        Task<WarehouseDto> CreateAsync(WarehouseDto warehouseDto);
        Task<WarehouseDto?> UpdateAsync(int id, WarehouseDto warehouseDto);
        Task<bool> DeleteAsync(int id);
    }
}
