using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.StockMovementType;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.StockMovementType
{
    public class GetStockMovementTypeByCodeUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<GetStockMovementTypeByCodeUseCase> _logger;

        public GetStockMovementTypeByCodeUseCase(IUnitOfWork unitOfWork, IMapper mapper, ILogger<GetStockMovementTypeByCodeUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<StockMovementTypeDto?> ExecuteAsync(string code)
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
    }
}
