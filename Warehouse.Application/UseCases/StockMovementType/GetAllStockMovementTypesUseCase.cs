using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.StockMovementType;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.StockMovementType
{
    public class GetAllStockMovementTypesUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<GetAllStockMovementTypesUseCase> _logger;

        public GetAllStockMovementTypesUseCase(IUnitOfWork unitOfWork, IMapper mapper, ILogger<GetAllStockMovementTypesUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<List<StockMovementTypeDto>> ExecuteAsync()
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
    }
}
