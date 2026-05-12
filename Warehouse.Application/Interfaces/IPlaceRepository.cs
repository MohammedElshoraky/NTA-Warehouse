using System;
using System.Collections.Generic;
using System.Text;
using warehouse.Domain.Entities;

namespace Warehouse.Application.Interfaces
{
    public interface IPlaceRepository : IRepository<Place>
    {
        Task<Place?> GetByCodeAsync(string code);
        Task<IEnumerable<Place>> GetByBuildingIdAsync(long buildingId);
        Task<IEnumerable<Place>> GetByPlaceTypeIdAsync(long placeTypeId);
        Task<IEnumerable<Place>> GetByFloorNumberIdAsync(long floorNumberId);
        Task<IEnumerable<Place>> GetByWingIdAsync(long wingId);
        Task<IEnumerable<Place>> GetActivePlacesAsync();
        Task<bool> CodeExistsAsync(string code, long? excludeId = null);
        Task<IEnumerable<Place>> GetByUserIdAsync(long userId);
        Task<IEnumerable<Place>> GetPlacesWithDetailsAsync();
        Task<Place?> GetPlaceWithDetailsByIdAsync(long id);
    }
}
