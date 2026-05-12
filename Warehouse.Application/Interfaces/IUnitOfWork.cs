using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Text;
using warehouse.Domain.Entities;

namespace Warehouse.Application.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IWarehouseRepository Warehouses { get; }
        IItemRepository Items { get; }
        IItemCategoryRepository ItemCategories { get; }
        IUnitRepository Units { get; }
        IStockMovementTypeRepository StockMovementTypes { get; }
        IStockMovementRepository StockMovements { get; }
        IStockMovementLineRepository StockMovementLines { get; }

        IPlaceTypeRepository PlaceTypes { get; }

        IBuildingRepository Buildings { get; }

        IFloorNumberRepository FloorNumbers { get; }
        IWingRepository Wings { get; }

        IPlaceRepository Places { get; }

        IUserRepository Users { get; }

        // Basic Operations
        Task<int> SaveChangesAsync();

        // Transaction Operations
        Task<IDbContextTransaction> BeginTransactionAsync();
        Task CommitAsync();
        Task RollbackAsync();

        // Transaction with specific isolation level
        Task<IDbContextTransaction> BeginTransactionAsync(System.Data.IsolationLevel isolationLevel);
    }
}
