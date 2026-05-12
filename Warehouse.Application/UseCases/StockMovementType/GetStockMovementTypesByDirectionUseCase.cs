using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.StockMovementType;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.StockMovementType
{
    public class GetStockMovementTypesByDirectionUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<GetStockMovementTypesByDirectionUseCase> _logger;

        public GetStockMovementTypesByDirectionUseCase(IUnitOfWork unitOfWork, IMapper mapper, ILogger<GetStockMovementTypesByDirectionUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<List<StockMovementTypeDto>> ExecuteAsync(byte direction)
        {
            try
            {
                if (direction < 1 || direction > 4)
                {
                    throw new ArgumentException($"Invalid direction value. Must be between 1 and 4.");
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
    }
}
