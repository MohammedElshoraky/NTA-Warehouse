using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.PlaceType;

namespace Warehouse.Application.Interfaces
{
    public interface IPlaceTypeService
    {
        Task<List<PlaceTypeDto>> GetAllAsync();
        Task<List<PlaceTypeDto>> GetActivePlaceTypesAsync();
        Task<PlaceTypeDto?> GetByIdAsync(int id);
        Task<PlaceTypeDto?> GetByNameEnAsync(string nameEn);
        Task<PlaceTypeDto?> GetByNameArAsync(string nameAr);
        Task<List<PlaceTypeDto>> GetByUserIdAsync(int userId);
        Task<PlaceTypeDto> CreateAsync(CreatePlaceTypeRequest request);
        Task<PlaceTypeDto?> UpdateAsync(int id, UpdatePlaceTypeRequest request);
        Task<bool> DeleteAsync(int id);
        Task<bool> ToggleActiveAsync(int id, bool isActive);
        Task<bool> NameEnExistsAsync(string nameEn, int? excludeId = null);
        Task<bool> NameArExistsAsync(string nameAr, int? excludeId = null);
    }
}
