using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.Place;

namespace Warehouse.Application.Interfaces
{
    public interface IPlaceService
    {
        Task<List<PlaceDto>> GetAllAsync();
        Task<List<PlaceDto>> GetActivePlacesAsync();
        Task<PlaceDto?> GetByIdAsync(int id);
        Task<PlaceDto?> GetByCodeAsync(string code);
        Task<List<PlaceDto>> GetByBuildingIdAsync(int buildingId);
        Task<List<PlaceDto>> GetByPlaceTypeIdAsync(int placeTypeId);
        Task<List<PlaceDto>> GetByFloorNumberIdAsync(int floorNumberId);
        Task<List<PlaceDto>> GetByWingIdAsync(int wingId);
        Task<List<PlaceDto>> GetByUserIdAsync(int userId);
        Task<PlaceDto> CreateAsync(CreatePlaceRequest request);
        Task<PlaceDto?> UpdateAsync(int id, UpdatePlaceRequest request);
        Task<bool> DeleteAsync(int id);
        Task<bool> ToggleActiveAsync(int id, bool isActive);
        Task<bool> CodeExistsAsync(string code, int? excludeId = null);
    }
}
