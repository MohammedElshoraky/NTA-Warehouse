using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.FloorNumber;

namespace Warehouse.Application.Interfaces
{
    public interface IFloorNumberService
    {
        Task<List<FloorNumberDto>> GetAllAsync();
        Task<List<FloorNumberDto>> GetActiveFloorNumbersAsync();
        Task<FloorNumberDto?> GetByIdAsync(int id);
        Task<FloorNumberDto?> GetByNameEnAsync(string nameEn);
        Task<FloorNumberDto?> GetByNameArAsync(string nameAr);
        Task<List<FloorNumberDto>> GetByUserIdAsync(int userId);
        Task<FloorNumberDto> CreateAsync(CreateFloorNumberRequest request);
        Task<FloorNumberDto?> UpdateAsync(int id, UpdateFloorNumberRequest request);
        Task<bool> DeleteAsync(int id);
        Task<bool> ToggleActiveAsync(int id, bool isActive);
        Task<bool> NameEnExistsAsync(string nameEn, int? excludeId = null);
        Task<bool> NameArExistsAsync(string nameAr, int? excludeId = null);
    }
}
