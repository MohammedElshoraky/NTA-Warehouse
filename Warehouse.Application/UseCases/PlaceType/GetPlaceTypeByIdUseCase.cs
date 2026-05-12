using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.PlaceType;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.PlaceType
{
    public class GetPlaceTypeByIdUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<GetPlaceTypeByIdUseCase> _logger;

        public GetPlaceTypeByIdUseCase(IUnitOfWork unitOfWork, IMapper mapper, ILogger<GetPlaceTypeByIdUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<PlaceTypeDto?> ExecuteAsync(long id)
        {
            try
            {
                var entity = await _unitOfWork.PlaceTypes.GetByIdAsync(Convert.ToInt32(id));
                return entity == null ? null : _mapper.Map<PlaceTypeDto>(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting place type by id: {Id}", id);
                throw;
            }
        }
    }
}
