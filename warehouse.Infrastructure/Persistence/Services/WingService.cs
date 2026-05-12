using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.Wing;
using Warehouse.Application.Interfaces;

namespace warehouse.Infrastructure.Persistence.Services
{
    public class WingService : IWingService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<WingService> _logger;

        public WingService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<WingService> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<List<WingDto>> GetAllAsync()
        {
            try
            {
                var entities = await _unitOfWork.Wings.GetAllAsync();
                return _mapper.Map<List<WingDto>>(entities);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all wings");
                throw;
            }
        }

        public async Task<List<WingDto>> GetActiveWingsAsync()
        {
            try
            {
                var entities = await _unitOfWork.Wings.GetActiveWingsAsync();
                return _mapper.Map<List<WingDto>>(entities);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting active wings");
                throw;
            }
        }

        public async Task<WingDto?> GetByIdAsync(int id)
        {
            try
            {
                var entity = await _unitOfWork.Wings.GetByIdAsync(id);
                return entity == null ? null : _mapper.Map<WingDto>(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting wing by id: {Id}", id);
                throw;
            }
        }

        public async Task<WingDto?> GetByNameEnAsync(string nameEn)
        {
            try
            {
                var entity = await _unitOfWork.Wings.GetByNameEnAsync(nameEn);
                return entity == null ? null : _mapper.Map<WingDto>(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting wing by nameEn: {NameEn}", nameEn);
                throw;
            }
        }

        public async Task<WingDto?> GetByNameArAsync(string nameAr)
        {
            try
            {
                var entity = await _unitOfWork.Wings.GetByNameArAsync(nameAr);
                return entity == null ? null : _mapper.Map<WingDto>(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting wing by nameAr: {NameAr}", nameAr);
                throw;
            }
        }

        public async Task<List<WingDto>> GetByUserIdAsync(int userId)
        {
            try
            {
                var entities = await _unitOfWork.Wings.GetByUserIdAsync(userId);
                return _mapper.Map<List<WingDto>>(entities);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting wings by userId: {UserId}", userId);
                throw;
            }
        }

        public async Task<WingDto> CreateAsync(CreateWingRequest request)
        {
            try
            {
                if (await _unitOfWork.Wings.NameEnExistsAsync(request.NameEn))
                {
                    throw new InvalidOperationException($"Wing with NameEn '{request.NameEn}' already exists.");
                }

                if (await _unitOfWork.Wings.NameArExistsAsync(request.NameAr))
                {
                    throw new InvalidOperationException($"Wing with NameAr '{request.NameAr}' already exists.");
                }

                var entity = _mapper.Map<warehouse.Domain.Entities.Wing>(request);
                await _unitOfWork.Wings.AddAsync(entity);
                await _unitOfWork.SaveChangesAsync();

                return await GetByIdAsync(Convert.ToInt32(entity.Id)) ??
                       throw new Exception("Failed to retrieve created wing");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating wing");
                throw;
            }
        }

        public async Task<WingDto?> UpdateAsync(int id, UpdateWingRequest request)
        {
            try
            {
                var entity = await _unitOfWork.Wings.GetByIdAsync(id);
                if (entity == null) return null;

                if (!string.IsNullOrWhiteSpace(request.NameEn) &&
                    request.NameEn != entity.NameEn &&
                    await _unitOfWork.Wings.NameEnExistsAsync(request.NameEn, id))
                {
                    throw new InvalidOperationException($"Wing with NameEn '{request.NameEn}' already exists.");
                }

                if (!string.IsNullOrWhiteSpace(request.NameAr) &&
                    request.NameAr != entity.NameAr &&
                    await _unitOfWork.Wings.NameArExistsAsync(request.NameAr, id))
                {
                    throw new InvalidOperationException($"Wing with NameAr '{request.NameAr}' already exists.");
                }

                _mapper.Map(request, entity);
                _unitOfWork.Wings.Update(entity);
                await _unitOfWork.SaveChangesAsync();

                return await GetByIdAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating wing: {Id}", id);
                throw;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var entity = await _unitOfWork.Wings.GetByIdAsync(id);
                if (entity == null) return false;

                // Soft delete
                entity.DeletedAt = DateTime.Now;
                _unitOfWork.Wings.Update(entity);
                await _unitOfWork.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting wing: {Id}", id);
                throw;
            }
        }

        public async Task<bool> ToggleActiveAsync(int id, bool isActive)
        {
            try
            {
                var entity = await _unitOfWork.Wings.GetByIdAsync(id);
                if (entity == null) return false;

                entity.Activation = isActive ? (byte)1 : (byte)0;
                _unitOfWork.Wings.Update(entity);
                await _unitOfWork.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error toggling active status for wing: {Id}", id);
                throw;
            }
        }

        public async Task<bool> NameEnExistsAsync(string nameEn, int? excludeId = null)
        {
            return await _unitOfWork.Wings.NameEnExistsAsync(nameEn, excludeId);
        }

        public async Task<bool> NameArExistsAsync(string nameAr, int? excludeId = null)
        {
            return await _unitOfWork.Wings.NameArExistsAsync(nameAr, excludeId);
        }
    }
}
