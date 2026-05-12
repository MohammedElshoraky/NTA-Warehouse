using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.ItemCategory;
using Warehouse.Application.Interfaces;

namespace warehouse.Infrastructure.Persistence.Repositories
{
    public class ItemCategoryService : IItemCategoryService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<ItemCategoryService> _logger;

        public ItemCategoryService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<ItemCategoryService> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<List<ItemCategoryDto>> GetAllAsync()
        {
            try
            {
                var entities = await _unitOfWork.ItemCategories.GetAllAsync();
                return _mapper.Map<List<ItemCategoryDto>>(entities);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all item categories");
                throw;
            }
        }

        public async Task<List<ItemCategoryDto>> GetActiveCategoriesAsync()
        {
            try
            {
                var entities = await _unitOfWork.ItemCategories.GetActiveCategoriesAsync();
                var dtos = _mapper.Map<List<ItemCategoryDto>>(entities);

                // حساب عدد الأصناف لكل فئة
                foreach (var dto in dtos)
                {
                    dto.ItemsCount = await _unitOfWork.ItemCategories.GetItemsCountAsync(dto.Id);
                }

                return dtos;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting active item categories");
                throw;
            }
        }

        public async Task<ItemCategoryDto?> GetByIdAsync(int id)
        {
            try
            {
                var entity = await _unitOfWork.ItemCategories.GetByIdAsync(id);
                if (entity == null) return null;

                var dto = _mapper.Map<ItemCategoryDto>(entity);
                dto.ItemsCount = await _unitOfWork.ItemCategories.GetItemsCountAsync(id);
                return dto;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting item category by id: {Id}", id);
                throw;
            }
        }

        public async Task<ItemCategoryDto?> GetByCodeAsync(string code)
        {
            try
            {
                var entity = await _unitOfWork.ItemCategories.GetByCodeAsync(code);
                if (entity == null) return null;

                var dto = _mapper.Map<ItemCategoryDto>(entity);
                dto.ItemsCount = await _unitOfWork.ItemCategories.GetItemsCountAsync(entity.Id);
                return dto;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting item category by code: {Code}", code);
                throw;
            }
        }

        public async Task<ItemCategoryDto> CreateAsync(CreateItemCategoryRequest request)
        {
            try
            {
                if (await _unitOfWork.ItemCategories.CodeExistsAsync(request.Code))
                {
                    throw new InvalidOperationException($"Item category with code '{request.Code}' already exists.");
                }

                var entity = _mapper.Map<Domain.Entities.ItemCategory>(request);
                await _unitOfWork.ItemCategories.AddAsync(entity);
                await _unitOfWork.SaveChangesAsync();

                var createdCategory = await _unitOfWork.ItemCategories.GetByIdAsync(entity.Id);
                var dto = _mapper.Map<ItemCategoryDto>(createdCategory);
                dto.ItemsCount = 0; // فئة جديدة ليس لها أصناف بعد
                return dto;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating item category");
                throw;
            }
        }

        public async Task<ItemCategoryDto?> UpdateAsync(int id, UpdateItemCategoryRequest request)
        {
            try
            {
                var entity = await _unitOfWork.ItemCategories.GetByIdAsync(id);
                if (entity == null) return null;

                if (!string.IsNullOrWhiteSpace(request.Code) &&
                    request.Code != entity.Code &&
                    await _unitOfWork.ItemCategories.CodeExistsAsync(request.Code, id))
                {
                    throw new InvalidOperationException($"Item category with code '{request.Code}' already exists.");
                }

                _mapper.Map(request, entity);
                _unitOfWork.ItemCategories.Update(entity);
                await _unitOfWork.SaveChangesAsync();

                var updatedCategory = await _unitOfWork.ItemCategories.GetByIdAsync(id);
                var dto = _mapper.Map<ItemCategoryDto>(updatedCategory);
                dto.ItemsCount = await _unitOfWork.ItemCategories.GetItemsCountAsync(id);
                return dto;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating item category: {Id}", id);
                throw;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var entity = await _unitOfWork.ItemCategories.GetByIdAsync(id);
                if (entity == null) return false;

                _unitOfWork.ItemCategories.Delete(entity);
                await _unitOfWork.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting item category: {Id}", id);
                throw;
            }
        }

        public async Task<bool> DeleteWithValidationAsync(int id)
        {
            try
            {
                var entity = await _unitOfWork.ItemCategories.GetWithItemsAsync(id);
                if (entity == null) return false;

                // التحقق من وجود أصناف مرتبطة
                if (entity.Items.Any())
                {
                    throw new InvalidOperationException(
                        $"Cannot delete category '{entity.Name}' because it has {entity.Items.Count} associated items.");
                }

                _unitOfWork.ItemCategories.Delete(entity);
                await _unitOfWork.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting item category with validation: {Id}", id);
                throw;
            }
        }

        public async Task<bool> ToggleActiveAsync(int id, bool isActive)
        {
            try
            {
                var entity = await _unitOfWork.ItemCategories.GetByIdAsync(id);
                if (entity == null) return false;

                entity.IsActive = isActive;
                _unitOfWork.ItemCategories.Update(entity);
                await _unitOfWork.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error toggling active status for item category: {Id}", id);
                throw;
            }
        }

        public async Task<bool> CodeExistsAsync(string code, int? excludeId = null)
        {
            return await _unitOfWork.ItemCategories.CodeExistsAsync(code, excludeId);
        }

        public async Task<int> GetItemsCountAsync(int id)
        {
            return await _unitOfWork.ItemCategories.GetItemsCountAsync(id);
        }
    }
}
