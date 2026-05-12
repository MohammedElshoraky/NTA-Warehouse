using System;
using System.Collections.Generic;
using System.Text;
using warehouse.Domain.Entities;

namespace Warehouse.Application.Interfaces
{
    public interface IFloorNumberRepository : IRepository<FloorNumber>
    {
        Task<FloorNumber?> GetByNameEnAsync(string nameEn);
        Task<FloorNumber?> GetByNameArAsync(string nameAr);
        Task<IEnumerable<FloorNumber>> GetActiveFloorNumbersAsync();
        Task<bool> NameEnExistsAsync(string nameEn, long? excludeId = null);
        Task<bool> NameArExistsAsync(string nameAr, long? excludeId = null);
        Task<IEnumerable<FloorNumber>> GetByUserIdAsync(long userId);
        Task<IEnumerable<FloorNumber>> GetActiveFloorNumbersByUserIdAsync(long userId);
    }
}
