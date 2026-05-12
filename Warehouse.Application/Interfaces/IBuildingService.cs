using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.Building;

namespace Warehouse.Application.Interfaces
{
    public interface IBuildingService
    {
        Task<List<BuildingDto>> GetAllAsync();
        Task<List<BuildingDto>> GetActiveBuildingsAsync();
        Task<BuildingDto?> GetByIdAsync(int id);
        Task<BuildingDto?> GetByNameEnAsync(string nameEn);
        Task<BuildingDto?> GetByNameArAsync(string nameAr);
        Task<List<BuildingDto>> GetByUserIdAsync(int userId);
        Task<BuildingDto> CreateAsync(CreateBuildingRequest request);
        Task<BuildingDto?> UpdateAsync(int id, UpdateBuildingRequest request);
        Task<bool> DeleteAsync(int id);
        Task<bool> ToggleActiveAsync(int id, bool isActive);
        Task<bool> NameEnExistsAsync(string nameEn, int? excludeId = null);
        Task<bool> NameArExistsAsync(string nameAr, int? excludeId = null);
    }
}
