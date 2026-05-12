using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.Place;
using Warehouse.Application.Interfaces;

namespace warehouse.Infrastructure.Persistence.Services
{
    public class PlaceService : IPlaceService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<PlaceService> _logger;

        public PlaceService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<PlaceService> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<List<PlaceDto>> GetAllAsync()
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

        public async Task<List<PlaceDto>> GetActivePlacesAsync()
        {
            try
            {
                var entities = await _unitOfWork.Places.GetActivePlacesAsync();
                return _mapper.Map<List<PlaceDto>>(entities);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting active places");
                throw;
            }
        }

        public async Task<PlaceDto?> GetByIdAsync(int id)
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

        public async Task<PlaceDto?> GetByCodeAsync(string code)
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

        public async Task<List<PlaceDto>> GetByBuildingIdAsync(int buildingId)
        {
            try
            {
                var entities = await _unitOfWork.Places.GetByBuildingIdAsync(buildingId);
                return _mapper.Map<List<PlaceDto>>(entities);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting places by buildingId: {BuildingId}", buildingId);
                throw;
            }
        }

        public async Task<List<PlaceDto>> GetByPlaceTypeIdAsync(int placeTypeId)
        {
            try
            {
                var entities = await _unitOfWork.Places.GetByPlaceTypeIdAsync(placeTypeId);
                return _mapper.Map<List<PlaceDto>>(entities);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting places by placeTypeId: {PlaceTypeId}", placeTypeId);
                throw;
            }
        }

        public async Task<List<PlaceDto>> GetByFloorNumberIdAsync(int floorNumberId)
        {
            try
            {
                var entities = await _unitOfWork.Places.GetByFloorNumberIdAsync(floorNumberId);
                return _mapper.Map<List<PlaceDto>>(entities);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting places by floorNumberId: {FloorNumberId}", floorNumberId);
                throw;
            }
        }

        public async Task<List<PlaceDto>> GetByWingIdAsync(int wingId)
        {
            try
            {
                var entities = await _unitOfWork.Places.GetByWingIdAsync(wingId);
                return _mapper.Map<List<PlaceDto>>(entities);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting places by wingId: {WingId}", wingId);
                throw;
            }
        }

        public async Task<List<PlaceDto>> GetByUserIdAsync(int userId)
        {
            try
            {
                var entities = await _unitOfWork.Places.GetByUserIdAsync(userId);
                return _mapper.Map<List<PlaceDto>>(entities);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting places by userId: {UserId}", userId);
                throw;
            }
        }

        public async Task<PlaceDto> CreateAsync(CreatePlaceRequest request)
        {
            try
            {
                if (await _unitOfWork.Places.CodeExistsAsync(request.Code))
                {
                    throw new InvalidOperationException($"Place with Code '{request.Code}' already exists.");
                }

                // Validate all foreign keys exist
                var building = await _unitOfWork.Buildings.GetByIdAsync(Convert.ToInt32(request.BuildingId));
                if (building == null) throw new InvalidOperationException($"Building with Id '{request.BuildingId}' not found.");

                var placeType = await _unitOfWork.PlaceTypes.GetByIdAsync(Convert.ToInt32(request.PlaceTypeId));
                if (placeType == null) throw new InvalidOperationException($"PlaceType with Id '{request.PlaceTypeId}' not found.");

                var floorNumber = await _unitOfWork.FloorNumbers.GetByIdAsync(Convert.ToInt32(request.FloorNumberId));
                if (floorNumber == null) throw new InvalidOperationException($"FloorNumber with Id '{request.FloorNumberId}' not found.");

                var wing = await _unitOfWork.Wings.GetByIdAsync(Convert.ToInt32(request.WingId));
                if (wing == null) throw new InvalidOperationException($"Wing with Id '{request.WingId}' not found.");

                var entity = _mapper.Map<warehouse.Domain.Entities.Place>(request);
                await _unitOfWork.Places.AddAsync(entity);
                await _unitOfWork.SaveChangesAsync();

                return await GetByIdAsync(Convert.ToInt32(entity.Id)) ??
                       throw new Exception("Failed to retrieve created place");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating place");
                throw;
            }
        }

        public async Task<PlaceDto?> UpdateAsync(int id, UpdatePlaceRequest request)
        {
            try
            {
                var entity = await _unitOfWork.Places.GetByIdAsync(id);
                if (entity == null) return null;

                if (!string.IsNullOrWhiteSpace(request.Code) &&
                    request.Code != entity.Code &&
                    await _unitOfWork.Places.CodeExistsAsync(request.Code, id))
                {
                    throw new InvalidOperationException($"Place with Code '{request.Code}' already exists.");
                }

                _mapper.Map(request, entity);
                _unitOfWork.Places.Update(entity);
                await _unitOfWork.SaveChangesAsync();

                return await GetByIdAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating place: {Id}", id);
                throw;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var entity = await _unitOfWork.Places.GetByIdAsync(id);
                if (entity == null) return false;

                entity.DeletedAt = DateTime.Now;
                _unitOfWork.Places.Update(entity);
                await _unitOfWork.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting place: {Id}", id);
                throw;
            }
        }

        public async Task<bool> ToggleActiveAsync(int id, bool isActive)
        {
            try
            {
                var entity = await _unitOfWork.Places.GetByIdAsync(id);
                if (entity == null) return false;

                entity.Activation = isActive ? (byte)1 : (byte)0;
                _unitOfWork.Places.Update(entity);
                await _unitOfWork.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error toggling active status for place: {Id}", id);
                throw;
            }
        }

        public async Task<bool> CodeExistsAsync(string code, int? excludeId = null)
        {
            return await _unitOfWork.Places.CodeExistsAsync(code, excludeId);
        }
    }
}
