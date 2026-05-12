using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using warehouse.Domain.Entities;
using Warehouse.Application.Contracts.Item;
using Warehouse.Application.Interfaces;

namespace warehouse.Infrastructure.Persistence.Repositories
{
    public class ItemService : IItemService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<ItemService> _logger;

        public ItemService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<ItemService> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<List<ItemDto>> GetAllAsync()
        {
            try
            {
                var entities = await _unitOfWork.Items.GetAllAsync();
                return _mapper.Map<List<ItemDto>>(entities);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all items");
                throw;
            }
        }

        public async Task<List<ItemDto>> GetActiveItemsAsync()
        {
            try
            {
                var entities = await _unitOfWork.Items.GetActiveItemsAsync();
                return _mapper.Map<List<ItemDto>>(entities);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting active items");
                throw;
            }
        }

        public async Task<ItemDto?> GetByIdAsync(int id)
        {
            try
            {
                var entity = await _unitOfWork.Items.GetByIdAsync(id);
                return entity == null ? null : _mapper.Map<ItemDto>(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting item by id: {Id}", id);
                throw;
            }
        }

        public async Task<ItemDto?> GetByCodeAsync(string code)
        {
            try
            {
                var entity = await _unitOfWork.Items.GetByCodeAsync(code);
                return entity == null ? null : _mapper.Map<ItemDto>(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting item by code: {Code}", code);
                throw;
            }
        }

        public async Task<ItemDto?> GetByBarcodeAsync(string barcode)
        {
            try
            {
                var entity = await _unitOfWork.Items.GetByBarcodeAsync(barcode);
                return entity == null ? null : _mapper.Map<ItemDto>(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting item by barcode: {Barcode}", barcode);
                throw;
            }
        }

        public async Task<List<ItemDto>> GetByCategoryAsync(int categoryId)
        {
            try
            {
                var entities = await _unitOfWork.Items.GetByCategoryAsync(categoryId);
                return _mapper.Map<List<ItemDto>>(entities);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting items by category: {CategoryId}", categoryId);
                throw;
            }
        }

        public async Task<ItemDto> CreateAsync(CreateItemRequest request)
        {
            try
            {
                // التحقق من تكرار الكود
                if (await _unitOfWork.Items.CodeExistsAsync(request.Code))
                {
                    throw new InvalidOperationException($"Item with code '{request.Code}' already exists.");
                }

                // التحقق من تكرار الباركود (إذا كان موجوداً)
                if (!string.IsNullOrWhiteSpace(request.Barcode) &&
                    await _unitOfWork.Items.BarcodeExistsAsync(request.Barcode))
                {
                    throw new InvalidOperationException($"Item with barcode '{request.Barcode}' already exists.");
                }

                var entity = _mapper.Map<Item>(request);
                await _unitOfWork.Items.AddAsync(entity);
                await _unitOfWork.SaveChangesAsync();

                return await GetByIdAsync(entity.Id) ??
                       throw new Exception("Failed to retrieve created item");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating item");
                throw;
            }
        }

        public async Task<ItemDto?> UpdateAsync(int id, UpdateItemRequest request)
        {
            try
            {
                var entity = await _unitOfWork.Items.GetByIdAsync(id);
                if (entity == null) return null;

                // التحقق من تكرار الكود (إذا تم التحديث)
                if (!string.IsNullOrWhiteSpace(request.Code) &&
                    request.Code != entity.Code &&
                    await _unitOfWork.Items.CodeExistsAsync(request.Code, id))
                {
                    throw new InvalidOperationException($"Item with code '{request.Code}' already exists.");
                }

                // التحقق من تكرار الباركود (إذا تم التحديث)
                if (!string.IsNullOrWhiteSpace(request.Barcode) &&
                    request.Barcode != entity.Barcode &&
                    await _unitOfWork.Items.BarcodeExistsAsync(request.Barcode, id))
                {
                    throw new InvalidOperationException($"Item with barcode '{request.Barcode}' already exists.");
                }

                _mapper.Map(request, entity);
                _unitOfWork.Items.Update(entity);
                await _unitOfWork.SaveChangesAsync();

                return await GetByIdAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating item: {Id}", id);
                throw;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var entity = await _unitOfWork.Items.GetByIdAsync(id);
                if (entity == null) return false;

                _unitOfWork.Items.Delete(entity);
                await _unitOfWork.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting item: {Id}", id);
                throw;
            }
        }

        public async Task<bool> ToggleActiveAsync(int id, bool isActive)
        {
            try
            {
                var entity = await _unitOfWork.Items.GetByIdAsync(id);
                if (entity == null) return false;

                entity.IsActive = isActive;
                _unitOfWork.Items.Update(entity);
                await _unitOfWork.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error toggling active status for item: {Id}", id);
                throw;
            }
        }

        public async Task<bool> CodeExistsAsync(string code, int? excludeId = null)
        {
            return await _unitOfWork.Items.CodeExistsAsync(code, excludeId);
        }

        public async Task<bool> BarcodeExistsAsync(string barcode, int? excludeId = null)
        {
            return await _unitOfWork.Items.BarcodeExistsAsync(barcode, excludeId);
        }
    }
}
