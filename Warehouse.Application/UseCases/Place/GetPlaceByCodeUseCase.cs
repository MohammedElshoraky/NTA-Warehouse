using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.Place;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.Place
{
    public class GetPlaceByCodeUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<GetPlaceByCodeUseCase> _logger;

        public GetPlaceByCodeUseCase(IUnitOfWork unitOfWork, IMapper mapper, ILogger<GetPlaceByCodeUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<PlaceDto?> ExecuteAsync(string code)
        {
            try
            {
                var entity = await _unitOfWork.Places.GetByCodeAsync(code);
                return entity == null ? null : _mapper.Map<PlaceDto>(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting place by code: {Code}", code);
                throw;
            }
        }
    }
}
