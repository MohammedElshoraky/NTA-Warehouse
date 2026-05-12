using System;
using System.Collections.Generic;
using System.Text;
using warehouse.Domain.Entities;

namespace Warehouse.Application.Interfaces
{
    public interface IWingRepository : IRepository<Wing>
    {
        Task<Wing?> GetByNameEnAsync(string nameEn);
        Task<Wing?> GetByNameArAsync(string nameAr);
        Task<IEnumerable<Wing>> GetActiveWingsAsync();
        Task<bool> NameEnExistsAsync(string nameEn, long? excludeId = null);
        Task<bool> NameArExistsAsync(string nameAr, long? excludeId = null);
        Task<IEnumerable<Wing>> GetByUserIdAsync(long userId);
        Task<IEnumerable<Wing>> GetActiveWingsByUserIdAsync(long userId);
    }
}
