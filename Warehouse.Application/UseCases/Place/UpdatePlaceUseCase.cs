using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.Place;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.Place
{
    public class UpdatePlaceUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<UpdatePlaceUseCase> _logger;

        public UpdatePlaceUseCase(IUnitOfWork unitOfWork, IMapper mapper, ILogger<UpdatePlaceUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<PlaceDto> ExecuteAsync(int id, UpdatePlaceRequest request)
        {
            try
            {
                var entity = await _unitOfWork.Places.GetByIdAsync(id);
                if (entity == null) throw new KeyNotFoundException("Place not found");

                // التحقق من تكرار الكود
                if (!string.IsNullOrWhiteSpace(request.Code) &&
                    request.Code != entity.Code &&
                    await _unitOfWork.Places.CodeExistsAsync(request.Code, id))
                {
                    throw new InvalidOperationException($"Place with Code '{request.Code}' already exists.");
                }

                // التحقق من وجود Building إذا تم التحديث
                if (request.BuildingId.HasValue && request.BuildingId.Value != entity.BuildingId)
                {
                    var building = await _unitOfWork.Buildings.GetByIdAsync(Convert.ToInt32(request.BuildingId.Value));
                    if (building == null)
                    {
                        throw new InvalidOperationException($"Building with Id '{request.BuildingId}' not found.");
                    }
                }

                // التحقق من وجود PlaceType إذا تم التحديث
                if (request.PlaceTypeId.HasValue && request.PlaceTypeId.Value != entity.PlaceTypeId)
                {
                    var placeType = await _unitOfWork.PlaceTypes.GetByIdAsync(Convert.ToInt32(request.PlaceTypeId.Value));
                    if (placeType == null)
                    {
                        throw new InvalidOperationException($"PlaceType with Id '{request.PlaceTypeId}' not found.");
                    }
                }

                // التحقق من وجود FloorNumber إذا تم التحديث
                if (request.FloorNumberId.HasValue && request.FloorNumberId.Value != entity.FloorNumberId)
                {
                    var floorNumber = await _unitOfWork.FloorNumbers.GetByIdAsync(Convert.ToInt32(request.FloorNumberId.Value));
                    if (floorNumber == null)
                    {
                        throw new InvalidOperationException($"FloorNumber with Id '{request.FloorNumberId}' not found.");
                    }
                }

                // التحقق من وجود Wing إذا تم التحديث
                if (request.WingId.HasValue && request.WingId.Value != entity.WingId)
                {
                    var wing = await _unitOfWork.Wings.GetByIdAsync(Convert.ToInt32(request.WingId.Value));
                    if (wing == null)
                    {
                        throw new InvalidOperationException($"Wing with Id '{request.WingId}' not found.");
                    }
                }

                _mapper.Map(request, entity);
                _unitOfWork.Places.Update(entity);
                await _unitOfWork.SaveChangesAsync();

                var updatedPlace = await _unitOfWork.Places.GetPlaceWithDetailsByIdAsync(id);
                return _mapper.Map<PlaceDto>(updatedPlace);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating place: {Id}", id);
                throw;
            }
        }
    }
}
