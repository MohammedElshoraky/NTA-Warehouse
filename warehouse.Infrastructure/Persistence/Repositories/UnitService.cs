using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.Unit;
using Warehouse.Application.Interfaces;

namespace warehouse.Infrastructure.Persistence.Repositories
{
    public class UnitService : IUnitService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<UnitService> _logger;

        public UnitService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<UnitService> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<List<UnitDto>> GetAllAsync()
        {
            try
            {
                var entities = await _unitOfWork.Units.GetAllAsync();
                var dtos = _mapper.Map<List<UnitDto>>(entities);

                foreach (var dto in dtos)
                {
                    dto.ItemsCount = await _unitOfWork.Units.GetItemsCountAsync(dto.Id);
                }

                return dtos;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all units");
                throw;
            }
        }

        public async Task<UnitDto?> GetByIdAsync(int id)
        {
            try
            {
                var entity = await _unitOfWork.Units.GetByIdAsync(id);
                if (entity == null) return null;

                var dto = _mapper.Map<UnitDto>(entity);
                dto.ItemsCount = await _unitOfWork.Units.GetItemsCountAsync(id);
                return dto;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting unit by id: {Id}", id);
                throw;
            }
        }

        public async Task<UnitDto?> GetByCodeAsync(string code)
        {
            try
            {
                var entity = await _unitOfWork.Units.GetByCodeAsync(code);
                if (entity == null) return null;

                var dto = _mapper.Map<UnitDto>(entity);
                dto.ItemsCount = await _unitOfWork.Units.GetItemsCountAsync(entity.Id);
                return dto;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting unit by code: {Code}", code);
                throw;
            }
        }

        public async Task<UnitDto> CreateAsync(CreateUnitRequest request)
        {
            try
            {
                if (await _unitOfWork.Units.CodeExistsAsync(request.Code))
                {
                    throw new InvalidOperationException($"Unit with code '{request.Code}' already exists.");
                }

                var entity = _mapper.Map<Domain.Entities.Unit>(request);
                await _unitOfWork.Units.AddAsync(entity);
                await _unitOfWork.SaveChangesAsync();

                var createdUnit = await _unitOfWork.Units.GetByIdAsync(entity.Id);
                var dto = _mapper.Map<UnitDto>(createdUnit);
                dto.ItemsCount = 0;
                return dto;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating unit");
                throw;
            }
        }

        public async Task<UnitDto?> UpdateAsync(int id, UpdateUnitRequest request)
        {
            try
            {
                var entity = await _unitOfWork.Units.GetByIdAsync(id);
                if (entity == null) return null;

                if (!string.IsNullOrWhiteSpace(request.Code) &&
                    request.Code != entity.Code &&
                    await _unitOfWork.Units.CodeExistsAsync(request.Code, id))
                {
                    throw new InvalidOperationException($"Unit with code '{request.Code}' already exists.");
                }

                _mapper.Map(request, entity);
                _unitOfWork.Units.Update(entity);
                await _unitOfWork.SaveChangesAsync();

                var updatedUnit = await _unitOfWork.Units.GetByIdAsync(id);
                var dto = _mapper.Map<UnitDto>(updatedUnit);
                dto.ItemsCount = await _unitOfWork.Units.GetItemsCountAsync(id);
                return dto;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating unit: {Id}", id);
                throw;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var entity = await _unitOfWork.Units.GetByIdAsync(id);
                if (entity == null) return false;

                _unitOfWork.Units.Delete(entity);
                await _unitOfWork.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting unit: {Id}", id);
                throw;
            }
        }

        public async Task<bool> DeleteWithValidationAsync(int id)
        {
            try
            {
                var entity = await _unitOfWork.Units.GetWithItemsAsync(id);
                if (entity == null) return false;

                if (entity.Items.Any() || entity.StockMovementLines.Any())
                {
                    var itemCount = entity.Items.Count;
                    var movementCount = entity.StockMovementLines.Count;
                    throw new InvalidOperationException(
                        $"Cannot delete unit '{entity.Name}' because it is used in {itemCount} items and {movementCount} stock movements.");
                }

                _unitOfWork.Units.Delete(entity);
                await _unitOfWork.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting unit with validation: {Id}", id);
                throw;
            }
        }

        public async Task<bool> CodeExistsAsync(string code, int? excludeId = null)
        {
            return await _unitOfWork.Units.CodeExistsAsync(code, excludeId);
        }

        public async Task<int> GetItemsCountAsync(int id)
        {
            return await _unitOfWork.Units.GetItemsCountAsync(id);
        }

        public async Task<bool> IsUsedAsync(int id)
        {
            var inItems = await _unitOfWork.Units.IsUsedInItemsAsync(id);
            var inMovements = await _unitOfWork.Units.IsUsedInStockMovementsAsync(id);
            return inItems || inMovements;
        }
    }
}
