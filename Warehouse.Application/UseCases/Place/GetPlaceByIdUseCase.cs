using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.Place;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.Place
{
    public class GetPlaceByIdUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<GetPlaceByIdUseCase> _logger;

        public GetPlaceByIdUseCase(IUnitOfWork unitOfWork, IMapper mapper, ILogger<GetPlaceByIdUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<PlaceDto?> ExecuteAsync(long id)
        {
            try
            {
                var entity = await _unitOfWork.Places.GetPlaceWithDetailsByIdAsync(id);
                return entity == null ? null : _mapper.Map<PlaceDto>(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting place by id: {Id}", id);
                throw;
            }
        }
    }
}
