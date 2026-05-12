using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.ItemCategory;

namespace Warehouse.Application.Interfaces
{
    public interface IItemCategoryService
    {
        Task<List<ItemCategoryDto>> GetAllAsync();
        Task<List<ItemCategoryDto>> GetActiveCategoriesAsync();
        Task<ItemCategoryDto?> GetByIdAsync(int id);
        Task<ItemCategoryDto?> GetByCodeAsync(string code);
        Task<ItemCategoryDto> CreateAsync(CreateItemCategoryRequest request);
        Task<ItemCategoryDto?> UpdateAsync(int id, UpdateItemCategoryRequest request);
        Task<bool> DeleteAsync(int id);
        Task<bool> DeleteWithValidationAsync(int id);
        Task<bool> ToggleActiveAsync(int id, bool isActive);
        Task<bool> CodeExistsAsync(string code, int? excludeId = null);
        Task<int> GetItemsCountAsync(int id);
    }
}
