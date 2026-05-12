using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.Building;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.Building
{
    public class GetAllBuildingsUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<GetAllBuildingsUseCase> _logger;

        public GetAllBuildingsUseCase(IUnitOfWork unitOfWork, IMapper mapper, ILogger<GetAllBuildingsUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<List<BuildingDto>> ExecuteAsync()
        {
            try
            {
                var entities = await _unitOfWork.Buildings.GetAllAsync();
                return _mapper.Map<List<BuildingDto>>(entities);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all buildings");
                throw;
            }
        }
    }
}
