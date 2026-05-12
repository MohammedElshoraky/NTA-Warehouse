using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.Place;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.Place
{
    public class CreatePlaceUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<CreatePlaceUseCase> _logger;

        public CreatePlaceUseCase(IUnitOfWork unitOfWork, IMapper mapper, ILogger<CreatePlaceUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<PlaceDto> ExecuteAsync(CreatePlaceRequest request)
        {
            try
            {
                // التحقق من وجود الكود
                if (await _unitOfWork.Places.CodeExistsAsync(request.Code))
                {
                    throw new InvalidOperationException($"Place with Code '{request.Code}' already exists.");
                }

                // التحقق من وجود Building
                var building = await _unitOfWork.Buildings.GetByIdAsync(Convert.ToInt32( request.BuildingId));
                if (building == null)
                {
                    throw new InvalidOperationException($"Building with Id '{request.BuildingId}' not found.");
                }

                // التحقق من وجود PlaceType
                var placeType = await _unitOfWork.PlaceTypes.GetByIdAsync(Convert.ToInt32(request.PlaceTypeId));
                if (placeType == null)
                {
                    throw new InvalidOperationException($"PlaceType with Id '{request.PlaceTypeId}' not found.");
                }

                // التحقق من وجود FloorNumber
                var floorNumber = await _unitOfWork.FloorNumbers.GetByIdAsync(Convert.ToInt32(request.FloorNumberId));
                if (floorNumber == null)
                {
                    throw new InvalidOperationException($"FloorNumber with Id '{request.FloorNumberId}' not found.");
                }

                // التحقق من وجود Wing
                var wing = await _unitOfWork.Wings.GetByIdAsync(Convert.ToInt32(request.WingId));
                if (wing == null)
                {
                    throw new InvalidOperationException($"Wing with Id '{request.WingId}' not found.");
                }

                var entity = _mapper.Map<warehouse.Domain.Entities.Place>(request);
                await _unitOfWork.Places.AddAsync(entity);
                await _unitOfWork.SaveChangesAsync();

                var createdPlace = await _unitOfWork.Places.GetPlaceWithDetailsByIdAsync(entity.Id);
                return _mapper.Map<PlaceDto>(createdPlace);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in CreatePlaceUseCase");
                throw;
            }
        }
    }
}
