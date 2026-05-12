using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.Building;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.Building
{
    public class GetBuildingByIdUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<GetBuildingByIdUseCase> _logger;

        public GetBuildingByIdUseCase(IUnitOfWork unitOfWork, IMapper mapper, ILogger<GetBuildingByIdUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<BuildingDto?> ExecuteAsync(int id)
        {
            try
            {
                var entity = await _unitOfWork.Buildings.GetByIdAsync(id);
                return entity == null ? null : _mapper.Map<BuildingDto>(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting building by id: {Id}", id);
                throw;
            }
        }
    }
}
