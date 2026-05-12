using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.Item;

namespace Warehouse.Application.Interfaces
{
    public interface IItemService
    {
        Task<List<ItemDto>> GetAllAsync();
        Task<List<ItemDto>> GetActiveItemsAsync();
        Task<ItemDto?> GetByIdAsync(int id);
        Task<ItemDto?> GetByCodeAsync(string code);
        Task<ItemDto?> GetByBarcodeAsync(string barcode);
        Task<List<ItemDto>> GetByCategoryAsync(int categoryId);
        Task<ItemDto> CreateAsync(CreateItemRequest request);
        Task<ItemDto?> UpdateAsync(int id, UpdateItemRequest request);
        Task<bool> DeleteAsync(int id);
        Task<bool> ToggleActiveAsync(int id, bool isActive);
        Task<bool> CodeExistsAsync(string code, int? excludeId = null);
        Task<bool> BarcodeExistsAsync(string barcode, int? excludeId = null);
    }
}
