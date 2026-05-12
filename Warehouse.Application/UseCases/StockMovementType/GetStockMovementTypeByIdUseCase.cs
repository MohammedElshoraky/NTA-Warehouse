using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.StockMovementType;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.StockMovementType
{
    public class GetStockMovementTypeByIdUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<GetStockMovementTypeByIdUseCase> _logger;

        public GetStockMovementTypeByIdUseCase(IUnitOfWork unitOfWork, IMapper mapper, ILogger<GetStockMovementTypeByIdUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<StockMovementTypeDto?> ExecuteAsync(int id)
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
    }
}
