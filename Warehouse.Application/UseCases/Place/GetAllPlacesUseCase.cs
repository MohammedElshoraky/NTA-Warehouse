using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.Place;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.Place
{
    public class GetAllPlacesUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<GetAllPlacesUseCase> _logger;

        public GetAllPlacesUseCase(IUnitOfWork unitOfWork, IMapper mapper, ILogger<GetAllPlacesUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<List<PlaceDto>> ExecuteAsync()
        {
            try
            {
                var entities = await _unitOfWork.Places.GetPlacesWithDetailsAsync();
                return _mapper.Map<List<PlaceDto>>(entities);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all places");
                throw;
            }
        }
    }
}
