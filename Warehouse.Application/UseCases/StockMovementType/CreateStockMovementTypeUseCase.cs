using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.StockMovementType;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.StockMovementType
{
    public class CreateStockMovementTypeUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<CreateStockMovementTypeUseCase> _logger;

        public CreateStockMovementTypeUseCase(IUnitOfWork unitOfWork, IMapper mapper, ILogger<CreateStockMovementTypeUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<StockMovementTypeDto> ExecuteAsync(CreateStockMovementTypeRequest request)
        {
            try
            {
                if (request.Direction < 1 || request.Direction > 4)
                {
                    throw new ArgumentException($"Invalid direction value. Must be between 1 and 4.");
                }

                if (await _unitOfWork.StockMovementTypes.CodeExistsAsync(request.Code))
                {
                    throw new InvalidOperationException($"Stock movement type with code '{request.Code}' already exists.");
                }

                var entity = _mapper.Map<warehouse.Domain.Entities.StockMovementType>(request);
                await _unitOfWork.StockMovementTypes.AddAsync(entity);
                await _unitOfWork.SaveChangesAsync();

                var createdType = await _unitOfWork.StockMovementTypes.GetByIdAsync(entity.Id);
                return _mapper.Map<StockMovementTypeDto>(createdType);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in CreateStockMovementTypeUseCase");
                throw;
            }
        }
    }
}
