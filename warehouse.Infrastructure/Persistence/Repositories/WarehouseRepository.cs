using Microsoft.EntityFrameworkCore;
using warehouse.Domain.Entities;
using warehouse.Infrastructure.Persistence;
using warehouse.Infrastructure.Persistence.Repositories;
using Warehouse.Application.Interfaces;

using Warehouse.Infrastructure.Persistence;

namespace Warehouse.Infrastructure.Persistence.Repositories;

public class WarehouseRepository
    : Repository<WarehouseEntity>, IWarehouseRepository
{
    public WarehouseRepository(warehouseDbContext context)
        : base(context)
    {
    }

    public async Task<WarehouseEntity?> GetByCodeAsync(string code)
    {
        return await _context.Set<WarehouseEntity>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Code == code);
    }
}
