using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using warehouse.Domain.Entities;
using Warehouse.Application.Contracts.Building;
using Warehouse.Application.Interfaces;

namespace warehouse.Infrastructure.Persistence.Services
{
    public class BuildingService : IBuildingService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<BuildingService> _logger;

        public BuildingService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<BuildingService> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<List<BuildingDto>> GetAllAsync()
        {
            try
            {
                var entities = await _unitOfWork.Buildings.GetAllAsync();
                return _mapper.Map<List<BuildingDto>>(entities);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all buildings");
                throw;
            }
        }

        public async Task<List<BuildingDto>> GetActiveBuildingsAsync()
        {
            try
            {
                var entities = await _unitOfWork.Buildings.GetActiveBuildingsAsync();
                return _mapper.Map<List<BuildingDto>>(entities);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting active buildings");
                throw;
            }
        }

        public async Task<BuildingDto?> GetByIdAsync(int id)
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

        public async Task<BuildingDto?> GetByNameEnAsync(string nameEn)
        {
            try
            {
                var entity = await _unitOfWork.Buildings.GetByNameEnAsync(nameEn);
                return entity == null ? null : _mapper.Map<BuildingDto>(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting building by nameEn: {NameEn}", nameEn);
                throw;
            }
        }

        public async Task<BuildingDto?> GetByNameArAsync(string nameAr)
        {
            try
            {
                var entity = await _unitOfWork.Buildings.GetByNameArAsync(nameAr);
                return entity == null ? null : _mapper.Map<BuildingDto>(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting building by nameAr: {NameAr}", nameAr);
                throw;
            }
        }

        public async Task<List<BuildingDto>> GetByUserIdAsync(int userId)
        {
            try
            {
                var entities = await _unitOfWork.Buildings.GetByUserIdAsync(userId);
                return _mapper.Map<List<BuildingDto>>(entities);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting buildings by userId: {UserId}", userId);
                throw;
            }
        }

        public async Task<BuildingDto> CreateAsync(CreateBuildingRequest request)
        {
            try
            {
                if (await _unitOfWork.Buildings.NameEnExistsAsync(request.NameEn))
                {
                    throw new InvalidOperationException($"Building with NameEn '{request.NameEn}' already exists.");
                }

                if (await _unitOfWork.Buildings.NameArExistsAsync(request.NameAr))
                {
                    throw new InvalidOperationException($"Building with NameAr '{request.NameAr}' already exists.");
                }

                var entity = _mapper.Map<Building>(request);
                await _unitOfWork.Buildings.AddAsync(entity);
                await _unitOfWork.SaveChangesAsync();

                return await GetByIdAsync(Convert.ToInt32(entity.Id) ) ??
                       throw new Exception("Failed to retrieve created building");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating building");
                throw;
            }
        }

        public async Task<BuildingDto?> UpdateAsync(int id, UpdateBuildingRequest request)
        {
            try
            {
                var entity = await _unitOfWork.Buildings.GetByIdAsync(id);
                if (entity == null) return null;

                if (!string.IsNullOrWhiteSpace(request.NameEn) &&
                    request.NameEn != entity.NameEn &&
                    await _unitOfWork.Buildings.NameEnExistsAsync(request.NameEn, id))
                {
                    throw new InvalidOperationException($"Building with NameEn '{request.NameEn}' already exists.");
                }

                if (!string.IsNullOrWhiteSpace(request.NameAr) &&
                    request.NameAr != entity.NameAr &&
                    await _unitOfWork.Buildings.NameArExistsAsync(request.NameAr, id))
                {
                    throw new InvalidOperationException($"Building with NameAr '{request.NameAr}' already exists.");
                }

                _mapper.Map(request, entity);
                _unitOfWork.Buildings.Update(entity);
                await _unitOfWork.SaveChangesAsync();

                return await GetByIdAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating building: {Id}", id);
                throw;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var entity = await _unitOfWork.Buildings.GetByIdAsync(id);
                if (entity == null) return false;

                // Soft delete
                entity.DeletedAt = DateTime.Now;
                _unitOfWork.Buildings.Update(entity);
                await _unitOfWork.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting building: {Id}", id);
                throw;
            }
        }

        public async Task<bool> ToggleActiveAsync(int id, bool isActive)
        {
            try
            {
                var entity = await _unitOfWork.Buildings.GetByIdAsync(id);
                if (entity == null) return false;

                entity.Activation = isActive ? (byte)1 : (byte)0;
                _unitOfWork.Buildings.Update(entity);
                await _unitOfWork.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error toggling active status for building: {Id}", id);
                throw;
            }
        }

        public async Task<bool> NameEnExistsAsync(string nameEn, int? excludeId = null)
        {
            return await _unitOfWork.Buildings.NameEnExistsAsync(nameEn, excludeId);
        }

        public async Task<bool> NameArExistsAsync(string nameAr, int? excludeId = null)
        {
            return await _unitOfWork.Buildings.NameArExistsAsync(nameAr, excludeId);
        }
    }
}
