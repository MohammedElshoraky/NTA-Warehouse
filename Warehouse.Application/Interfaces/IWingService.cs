using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.Wing;

namespace Warehouse.Application.Interfaces
{
    public interface IWingService
    {
        Task<List<WingDto>> GetAllAsync();
        Task<List<WingDto>> GetActiveWingsAsync();
        Task<WingDto?> GetByIdAsync(int id);
        Task<WingDto?> GetByNameEnAsync(string nameEn);
        Task<WingDto?> GetByNameArAsync(string nameAr);
        Task<List<WingDto>> GetByUserIdAsync(int userId);
        Task<WingDto> CreateAsync(CreateWingRequest request);
        Task<WingDto?> UpdateAsync(int id, UpdateWingRequest request);
        Task<bool> DeleteAsync(int id);
        Task<bool> ToggleActiveAsync(int id, bool isActive);
        Task<bool> NameEnExistsAsync(string nameEn, int? excludeId = null);
        Task<bool> NameArExistsAsync(string nameAr, int? excludeId = null);
    }
}
