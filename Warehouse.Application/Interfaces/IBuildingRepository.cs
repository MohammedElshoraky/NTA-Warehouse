using System;
using System.Collections.Generic;
using System.Text;
using warehouse.Domain.Entities;

namespace Warehouse.Application.Interfaces
{
    public interface IBuildingRepository : IRepository<Building>
    {
        Task<Building?> GetByNameEnAsync(string nameEn);
        Task<Building?> GetByNameArAsync(string nameAr);
        Task<IEnumerable<Building>> GetActiveBuildingsAsync();
        Task<bool> NameEnExistsAsync(string nameEn, long? excludeId = null);
        Task<bool> NameArExistsAsync(string nameAr, long? excludeId = null);
        Task<IEnumerable<Building>> GetByUserIdAsync(long userId);
        Task<IEnumerable<Building>> GetActiveBuildingsByUserIdAsync(long userId);
    }
}
