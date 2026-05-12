using System;
using System.Collections.Generic;
using System.Text;
using warehouse.Domain.Entities;

namespace Warehouse.Application.Interfaces
{
    public interface IPlaceTypeRepository : IRepository<PlaceType>
    {
        Task<PlaceType?> GetByNameEnAsync(string nameEn);
        Task<PlaceType?> GetByNameArAsync(string nameAr);
        Task<IEnumerable<PlaceType>> GetActivePlaceTypesAsync();
        Task<bool> NameEnExistsAsync(string nameEn, int? excludeId = null);
        Task<bool> NameArExistsAsync(string nameAr, int? excludeId = null);
        Task<IEnumerable<PlaceType>> GetByUserIdAsync(int userId);
    }
}
