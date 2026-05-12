using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.FloorNumber;
using Warehouse.Application.Interfaces;

namespace warehouse.Infrastructure.Persistence.Services
{
    public class FloorNumberService : IFloorNumberService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<FloorNumberService> _logger;

        public FloorNumberService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<FloorNumberService> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<List<FloorNumberDto>> GetAllAsync()
        {
            try
            {
                var entities = await _unitOfWork.FloorNumbers.GetAllAsync();
                return _mapper.Map<List<FloorNumberDto>>(entities);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all floor numbers");
                throw;
            }
        }

        public async Task<List<FloorNumberDto>> GetActiveFloorNumbersAsync()
        {
            try
            {
                var entities = await _unitOfWork.FloorNumbers.GetActiveFloorNumbersAsync();
                return _mapper.Map<List<FloorNumberDto>>(entities);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting active floor numbers");
                throw;
            }
        }

        public async Task<FloorNumberDto?> GetByIdAsync(int id)
        {
            try
            {
                var entity = await _unitOfWork.FloorNumbers.GetByIdAsync(id);
                return entity == null ? null : _mapper.Map<FloorNumberDto>(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting floor number by id: {Id}", id);
                throw;
            }
        }

        public async Task<FloorNumberDto?> GetByNameEnAsync(string nameEn)
        {
            try
            {
                var entity = await _unitOfWork.FloorNumbers.GetByNameEnAsync(nameEn);
                return entity == null ? null : _mapper.Map<FloorNumberDto>(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting floor number by nameEn: {NameEn}", nameEn);
                throw;
            }
        }

        public async Task<FloorNumberDto?> GetByNameArAsync(string nameAr)
        {
            try
            {
                var entity = await _unitOfWork.FloorNumbers.GetByNameArAsync(nameAr);
                return entity == null ? null : _mapper.Map<FloorNumberDto>(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting floor number by nameAr: {NameAr}", nameAr);
                throw;
            }
        }

        public async Task<List<FloorNumberDto>> GetByUserIdAsync(int userId)
        {
            try
            {
                var entities = await _unitOfWork.FloorNumbers.GetByUserIdAsync(userId);
                return _mapper.Map<List<FloorNumberDto>>(entities);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting floor numbers by userId: {UserId}", userId);
                throw;
            }
        }

        public async Task<FloorNumberDto> CreateAsync(CreateFloorNumberRequest request)
        {
            try
            {
                if (await _unitOfWork.FloorNumbers.NameEnExistsAsync(request.NameEn))
                {
                    throw new InvalidOperationException($"FloorNumber with NameEn '{request.NameEn}' already exists.");
                }

                if (await _unitOfWork.FloorNumbers.NameArExistsAsync(request.NameAr))
                {
                    throw new InvalidOperationException($"FloorNumber with NameAr '{request.NameAr}' already exists.");
                }

                var entity = _mapper.Map<warehouse.Domain.Entities.FloorNumber>(request);
                await _unitOfWork.FloorNumbers.AddAsync(entity);
                await _unitOfWork.SaveChangesAsync();

                return await GetByIdAsync(Convert.ToInt32(entity.Id)) ??
                       throw new Exception("Failed to retrieve created floor number");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating floor number");
                throw;
            }
        }

        public async Task<FloorNumberDto?> UpdateAsync(int id, UpdateFloorNumberRequest request)
        {
            try
            {
                var entity = await _unitOfWork.FloorNumbers.GetByIdAsync(id);
                if (entity == null) return null;

                if (!string.IsNullOrWhiteSpace(request.NameEn) &&
                    request.NameEn != entity.NameEn &&
                    await _unitOfWork.FloorNumbers.NameEnExistsAsync(request.NameEn, id))
                {
                    throw new InvalidOperationException($"FloorNumber with NameEn '{request.NameEn}' already exists.");
                }

                if (!string.IsNullOrWhiteSpace(request.NameAr) &&
                    request.NameAr != entity.NameAr &&
                    await _unitOfWork.FloorNumbers.NameArExistsAsync(request.NameAr, id))
                {
                    throw new InvalidOperationException($"FloorNumber with NameAr '{request.NameAr}' already exists.");
                }

                _mapper.Map(request, entity);
                _unitOfWork.FloorNumbers.Update(entity);
                await _unitOfWork.SaveChangesAsync();

                return await GetByIdAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating floor number: {Id}", id);
                throw;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var entity = await _unitOfWork.FloorNumbers.GetByIdAsync(id);
                if (entity == null) return false;

                // Soft delete
                entity.DeletedAt = DateTime.Now;
                _unitOfWork.FloorNumbers.Update(entity);
                await _unitOfWork.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting floor number: {Id}", id);
                throw;
            }
        }

        public async Task<bool> ToggleActiveAsync(int id, bool isActive)
        {
            try
            {
                var entity = await _unitOfWork.FloorNumbers.GetByIdAsync(id);
                if (entity == null) return false;

                entity.Activation = isActive ? (byte)1 : (byte)0;
                _unitOfWork.FloorNumbers.Update(entity);
                await _unitOfWork.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error toggling active status for floor number: {Id}", id);
                throw;
            }
        }

        public async Task<bool> NameEnExistsAsync(string nameEn, int? excludeId = null)
        {
            return await _unitOfWork.FloorNumbers.NameEnExistsAsync(nameEn, excludeId);
        }

        public async Task<bool> NameArExistsAsync(string nameAr, int? excludeId = null)
        {
            return await _unitOfWork.FloorNumbers.NameArExistsAsync(nameAr, excludeId);
        }
    }
}
