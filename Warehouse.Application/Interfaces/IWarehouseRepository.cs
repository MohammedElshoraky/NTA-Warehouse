using System;
using System.Collections.Generic;
using System.Text;
using warehouse.Domain.Entities;

namespace Warehouse.Application.Interfaces
{
    public interface IWarehouseRepository : IRepository<WarehouseEntity>
    {
        Task<WarehouseEntity?> GetByCodeAsync(string code);
    }
}
