using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.PlaceType;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.PlaceType
{
    public class GetAllPlaceTypesUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<GetAllPlaceTypesUseCase> _logger;

        public GetAllPlaceTypesUseCase(IUnitOfWork unitOfWork, IMapper mapper, ILogger<GetAllPlaceTypesUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<List<PlaceTypeDto>> ExecuteAsync()
        {
            try
            {
                var entities = await _unitOfWork.PlaceTypes.GetAllAsync();
                return _mapper.Map<List<PlaceTypeDto>>(entities);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all place types");
                throw;
            }
        }
    }
}
