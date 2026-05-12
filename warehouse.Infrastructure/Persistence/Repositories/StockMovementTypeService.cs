using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.StockMovementType;
using Warehouse.Application.Interfaces;

namespace warehouse.Infrastructure.Persistence.Repositories
{
    public class StockMovementTypeService : IStockMovementTypeService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<StockMovementTypeService> _logger;

        public StockMovementTypeService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<StockMovementTypeService> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<List<StockMovementTypeDto>> GetAllAsync()
        {
            try
            {
                var entities = await _unitOfWork.StockMovementTypes.GetAllAsync();
                var dtos = _mapper.Map<List<StockMovementTypeDto>>(entities);

                foreach (var dto in dtos)
                {
                    dto.MovementsCount = await _unitOfWork.StockMovementTypes.GetMovementsCountAsync(dto.Id);
                }

                return dtos;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all stock movement types");
                throw;
            }
        }

        public async Task<List<StockMovementTypeDto>> GetByDirectionAsync(byte direction)
        {
            try
            {
                if (!await IsDirectionValidAsync(direction))
                {
                    throw new ArgumentException($"Invalid direction value: {direction}");
                }

                var entities = await _unitOfWork.StockMovementTypes.GetByDirectionAsync(direction);
                var dtos = _mapper.Map<List<StockMovementTypeDto>>(entities);

                foreach (var dto in dtos)
                {
                    dto.MovementsCount = await _unitOfWork.StockMovementTypes.GetMovementsCountAsync(dto.Id);
                }

                return dtos;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting stock movement types by direction: {Direction}", direction);
                throw;
            }
        }

        public async Task<StockMovementTypeDto?> GetByIdAsync(int id)
        {
            try
            {
                var entity = await _unitOfWork.StockMovementTypes.GetByIdAsync(id);
                if (entity == null) return null;

                var dto = _mapper.Map<StockMovementTypeDto>(entity);
                dto.MovementsCount = await _unitOfWork.StockMovementTypes.GetMovementsCountAsync(id);
                return dto;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting stock movement type by id: {Id}", id);
                throw;
            }
        }

        public async Task<StockMovementTypeDto?> GetByCodeAsync(string code)
        {
            try
            {
                var entity = await _unitOfWork.StockMovementTypes.GetByCodeAsync(code);
                if (entity == null) return null;

                var dto = _mapper.Map<StockMovementTypeDto>(entity);
                dto.MovementsCount = await _unitOfWork.StockMovementTypes.GetMovementsCountAsync(entity.Id);
                return dto;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting stock movement type by code: {Code}", code);
                throw;
            }
        }

        public async Task<StockMovementTypeDto> CreateAsync(CreateStockMovementTypeRequest request)
        {
            try
            {
                if (!await IsDirectionValidAsync(request.Direction))
                {
                    throw new ArgumentException($"Invalid direction value: {request.Direction}");
                }

                if (await _unitOfWork.StockMovementTypes.CodeExistsAsync(request.Code))
                {
                    throw new InvalidOperationException($"Stock movement type with code '{request.Code}' already exists.");
                }

                var entity = _mapper.Map<Domain.Entities.StockMovementType>(request);
                await _unitOfWork.StockMovementTypes.AddAsync(entity);
                await _unitOfWork.SaveChangesAsync();

                var createdType = await _unitOfWork.StockMovementTypes.GetByIdAsync(entity.Id);
                var dto = _mapper.Map<StockMovementTypeDto>(createdType);
                dto.MovementsCount = 0;
                return dto;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating stock movement type");
                throw;
            }
        }

        public async Task<StockMovementTypeDto?> UpdateAsync(int id, UpdateStockMovementTypeRequest request)
        {
            try
            {
                var entity = await _unitOfWork.StockMovementTypes.GetByIdAsync(id);
                if (entity == null) return null;

                if (request.Direction.HasValue && !await IsDirectionValidAsync(request.Direction.Value))
                {
                    throw new ArgumentException($"Invalid direction value: {request.Direction}");
                }

                if (!string.IsNullOrWhiteSpace(request.Code) &&
                    request.Code != entity.Code &&
                    await _unitOfWork.StockMovementTypes.CodeExistsAsync(request.Code, id))
                {
                    throw new InvalidOperationException($"Stock movement type with code '{request.Code}' already exists.");
                }

                _mapper.Map(request, entity);
                _unitOfWork.StockMovementTypes.Update(entity);
                await _unitOfWork.SaveChangesAsync();

                var updatedType = await _unitOfWork.StockMovementTypes.GetByIdAsync(id);
                var dto = _mapper.Map<StockMovementTypeDto>(updatedType);
                dto.MovementsCount = await _unitOfWork.StockMovementTypes.GetMovementsCountAsync(id);
                return dto;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating stock movement type: {Id}", id);
                throw;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var entity = await _unitOfWork.StockMovementTypes.GetByIdAsync(id);
                if (entity == null) return false;

                _unitOfWork.StockMovementTypes.Delete(entity);
                await _unitOfWork.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting stock movement type: {Id}", id);
                throw;
            }
        }

        public async Task<bool> DeleteWithValidationAsync(int id)
        {
            try
            {
                var entity = await _unitOfWork.StockMovementTypes.GetWithMovementsAsync(id);
                if (entity == null) return false;

                if (entity.StockMovements.Any())
                {
                    throw new InvalidOperationException(
                        $"Cannot delete stock movement type '{entity.Name}' because it has {entity.StockMovements.Count} associated movements.");
                }

                _unitOfWork.StockMovementTypes.Delete(entity);
                await _unitOfWork.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting stock movement type with validation: {Id}", id);
                throw;
            }
        }

        public async Task<bool> CodeExistsAsync(string code, int? excludeId = null)
        {
            return await _unitOfWork.StockMovementTypes.CodeExistsAsync(code, excludeId);
        }

        public async Task<int> GetMovementsCountAsync(int id)
        {
            return await _unitOfWork.StockMovementTypes.GetMovementsCountAsync(id);
        }

        public async Task<bool> IsDirectionValidAsync(byte direction)
        {
            // تعريف القيم الصحيحة للاتجاهات
            var validDirections = new byte[] { 1, 2, 3, 4 };
            return validDirections.Contains(direction);
        }
    }
}
