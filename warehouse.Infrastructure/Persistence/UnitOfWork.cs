using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using warehouse.Domain.Entities;
using warehouse.Infrastructure.Persistence;
using warehouse.Infrastructure.Persistence.Repositories;
using Warehouse.Application.Interfaces;

namespace warehouse.Infrastructure.Persistence
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly warehouseDbContext _context;
        private IDbContextTransaction? _currentTransaction;

        // Repositories
        public IWarehouseRepository Warehouses { get; }
        public IItemRepository Items { get; }
        public IItemCategoryRepository ItemCategories { get; }
        public IUnitRepository Units { get; }
        public IStockMovementTypeRepository StockMovementTypes { get; }
        public IStockMovementRepository StockMovements { get; }
        public IStockMovementLineRepository StockMovementLines { get; }
        public IFloorNumberRepository FloorNumbers { get; }
        IBuildingRepository Buildings { get; } 
        public IPlaceTypeRepository PlaceTypes { get; }
        public IWingRepository Wings { get; }

        public IUserRepository Users { get; }

        public IPlaceRepository Places { get; }
        public UnitOfWork(
            warehouseDbContext context,
            IWarehouseRepository warehouseRepository,
            IItemRepository itemRepository,
            IItemCategoryRepository itemCategoryRepository,
            IUnitRepository unitRepository,
            IStockMovementTypeRepository stockMovementTypeRepository,
            IStockMovementRepository stockMovementRepository,
            IStockMovementLineRepository stockMovementLineRepository,
            IPlaceTypeRepository placeTypes,
            IFloorNumberRepository floorNumbers,
            IWingRepository wings,
            IPlaceRepository places,
             IUserRepository userRepository)
        {
            _context = context;
            Warehouses = warehouseRepository;
            Items = itemRepository;
            ItemCategories = itemCategoryRepository;
            Units = unitRepository;
            StockMovementTypes = stockMovementTypeRepository;
            StockMovements = stockMovementRepository;
            StockMovementLines = stockMovementLineRepository;
            PlaceTypes = placeTypes;
            FloorNumbers = floorNumbers;
            Wings = wings;
            Places = places;
            Users = userRepository;
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<IDbContextTransaction> BeginTransactionAsync()
        {
            if (_currentTransaction != null)
            {
                throw new InvalidOperationException("A transaction is already in progress.");
            }

            _currentTransaction = await _context.Database.BeginTransactionAsync();
            return _currentTransaction;
        }

        public async Task<IDbContextTransaction> BeginTransactionAsync(IsolationLevel isolationLevel)
        {
            if (_currentTransaction != null)
            {
                throw new InvalidOperationException("A transaction is already in progress.");
            }

            _currentTransaction = await _context.Database.BeginTransactionAsync(isolationLevel);
            return _currentTransaction;
        }

        public async Task CommitAsync()
        {
            if (_currentTransaction == null)
            {
                throw new InvalidOperationException("No transaction to commit.");
            }

            try
            {
                await SaveChangesAsync();
                await _currentTransaction.CommitAsync();
            }
            catch
            {
                await RollbackAsync();
                throw;
            }
            finally
            {
                await DisposeTransactionAsync();
            }
        }

        public async Task RollbackAsync()
        {
            if (_currentTransaction == null)
            {
                throw new InvalidOperationException("No transaction to rollback.");
            }

            try
            {
                await _currentTransaction.RollbackAsync();
            }
            finally
            {
                await DisposeTransactionAsync();
            }
        }

        private async Task DisposeTransactionAsync()
        {
            if (_currentTransaction != null)
            {
                await _currentTransaction.DisposeAsync();
                _currentTransaction = null;
            }
        }

        public bool HasActiveTransaction => _currentTransaction != null;

        IBuildingRepository IUnitOfWork.Buildings => Buildings;

        public IDbContextTransaction? GetCurrentTransaction() => _currentTransaction;

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                _currentTransaction?.Dispose();
                _context.Dispose();
            }
        }

        ~UnitOfWork()
        {
            Dispose(false);
        }
    }
}