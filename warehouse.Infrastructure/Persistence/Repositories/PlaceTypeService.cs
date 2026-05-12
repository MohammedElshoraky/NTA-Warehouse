using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using warehouse.Domain.Entities;
using Warehouse.Application.Contracts.PlaceType;
using Warehouse.Application.Interfaces;

namespace warehouse.Infrastructure.Persistence.Repositories
{
    public class PlaceTypeService : IPlaceTypeService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<PlaceTypeService> _logger;

        public PlaceTypeService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<PlaceTypeService> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<List<PlaceTypeDto>> GetAllAsync()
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

        public async Task<List<PlaceTypeDto>> GetActivePlaceTypesAsync()
        {
            try
            {
                var entities = await _unitOfWork.PlaceTypes.GetActivePlaceTypesAsync();
                return _mapper.Map<List<PlaceTypeDto>>(entities);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting active place types");
                throw;
            }
        }

        public async Task<PlaceTypeDto?> GetByIdAsync(int id)
        {
            try
            {
                var entity = await _unitOfWork.PlaceTypes.GetByIdAsync(id);
                return entity == null ? null : _mapper.Map<PlaceTypeDto>(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting place type by id: {Id}", id);
                throw;
            }
        }

        public async Task<PlaceTypeDto?> GetByNameEnAsync(string nameEn)
        {
            try
            {
                var entity = await _unitOfWork.PlaceTypes.GetByNameEnAsync(nameEn);
                return entity == null ? null : _mapper.Map<PlaceTypeDto>(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting place type by nameEn: {NameEn}", nameEn);
                throw;
            }
        }

        public async Task<PlaceTypeDto?> GetByNameArAsync(string nameAr)
        {
            try
            {
                var entity = await _unitOfWork.PlaceTypes.GetByNameArAsync(nameAr);
                return entity == null ? null : _mapper.Map<PlaceTypeDto>(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting place type by nameAr: {NameAr}", nameAr);
                throw;
            }
        }

        public async Task<List<PlaceTypeDto>> GetByUserIdAsync(int userId)
        {
            try
            {
                var entities = await _unitOfWork.PlaceTypes.GetByUserIdAsync(userId);
                return _mapper.Map<List<PlaceTypeDto>>(entities);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting place types by userId: {UserId}", userId);
                throw;
            }
        }

        public async Task<PlaceTypeDto> CreateAsync(CreatePlaceTypeRequest request)
        {
            try
            {
                if (await _unitOfWork.PlaceTypes.NameEnExistsAsync(request.NameEn))
                {
                    throw new InvalidOperationException($"PlaceType with NameEn '{request.NameEn}' already exists.");
                }

                if (await _unitOfWork.PlaceTypes.NameArExistsAsync(request.NameAr))
                {
                    throw new InvalidOperationException($"PlaceType with NameAr '{request.NameAr}' already exists.");
                }

                var entity = _mapper.Map<PlaceType>(request);
                await _unitOfWork.PlaceTypes.AddAsync(entity);
                await _unitOfWork.SaveChangesAsync();

                return await GetByIdAsync(Convert.ToInt32( entity.Id)) ??
                       throw new Exception("Failed to retrieve created place type");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating place type");
                throw;
            }
        }

        public async Task<PlaceTypeDto?> UpdateAsync(int id, UpdatePlaceTypeRequest request)
        {
            try
            {
                var entity = await _unitOfWork.PlaceTypes.GetByIdAsync(id);
                if (entity == null) return null;

                if (!string.IsNullOrWhiteSpace(request.NameEn) &&
                    request.NameEn != entity.NameEn &&
                    await _unitOfWork.PlaceTypes.NameEnExistsAsync(request.NameEn, id))
                {
                    throw new InvalidOperationException($"PlaceType with NameEn '{request.NameEn}' already exists.");
                }

                if (!string.IsNullOrWhiteSpace(request.NameAr) &&
                    request.NameAr != entity.NameAr &&
                    await _unitOfWork.PlaceTypes.NameArExistsAsync(request.NameAr, id))
                {
                    throw new InvalidOperationException($"PlaceType with NameAr '{request.NameAr}' already exists.");
                }

                _mapper.Map(request, entity);
                _unitOfWork.PlaceTypes.Update(entity);
                await _unitOfWork.SaveChangesAsync();

                return await GetByIdAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating place type: {Id}", id);
                throw;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var entity = await _unitOfWork.PlaceTypes.GetByIdAsync(id);
                if (entity == null) return false;

                // Soft delete
                entity.DeletedAt = DateTime.Now;
                _unitOfWork.PlaceTypes.Update(entity);
                await _unitOfWork.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting place type: {Id}", id);
                throw;
            }
        }

        public async Task<bool> ToggleActiveAsync(int id, bool isActive)
        {
            try
            {
                var entity = await _unitOfWork.PlaceTypes.GetByIdAsync(id);
                if (entity == null) return false;

                entity.Activation = isActive ? (byte)1 : (byte)0;
                _unitOfWork.PlaceTypes.Update(entity);
                await _unitOfWork.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error toggling active status for place type: {Id}", id);
                throw;
            }
        }

        public async Task<bool> NameEnExistsAsync(string nameEn, int? excludeId = null)
        {
            return await _unitOfWork.PlaceTypes.NameEnExistsAsync(nameEn, excludeId);
        }

        public async Task<bool> NameArExistsAsync(string nameAr, int? excludeId = null)
        {
            return await _unitOfWork.PlaceTypes.NameArExistsAsync(nameAr, excludeId);
        }
    }
}
