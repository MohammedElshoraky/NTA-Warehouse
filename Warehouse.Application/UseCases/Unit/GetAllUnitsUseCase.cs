using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.Unit;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.Unit
{
    public class GetAllUnitsUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<GetAllUnitsUseCase> _logger;

        public GetAllUnitsUseCase(IUnitOfWork unitOfWork, IMapper mapper, ILogger<GetAllUnitsUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<List<UnitDto>> ExecuteAsync()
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
    }
}
