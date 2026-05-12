using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.StockMovementType;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.StockMovementType
{
    public class UpdateStockMovementTypeUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<UpdateStockMovementTypeUseCase> _logger;

        public UpdateStockMovementTypeUseCase(IUnitOfWork unitOfWork, IMapper mapper, ILogger<UpdateStockMovementTypeUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<StockMovementTypeDto> ExecuteAsync(int id, UpdateStockMovementTypeRequest request)
        {
            try
            {
                var entity = await _unitOfWork.StockMovementTypes.GetByIdAsync(id);
                if (entity == null) throw new KeyNotFoundException("Stock movement type not found");

                if (request.Direction.HasValue && (request.Direction < 1 || request.Direction > 4))
                {
                    throw new ArgumentException($"Invalid direction value. Must be between 1 and 4.");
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
                return _mapper.Map<StockMovementTypeDto>(updatedType);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating stock movement type: {Id}", id);
                throw;
            }
        }
    }
}
