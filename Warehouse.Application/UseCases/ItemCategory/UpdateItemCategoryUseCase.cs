using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.ItemCategory;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.ItemCategory
{
    public class UpdateItemCategoryUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<UpdateItemCategoryUseCase> _logger;

        public UpdateItemCategoryUseCase(IUnitOfWork unitOfWork, IMapper mapper, ILogger<UpdateItemCategoryUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ItemCategoryDto> ExecuteAsync(int id, UpdateItemCategoryRequest request)
        {
            try
            {
                var entity = await _unitOfWork.ItemCategories.GetByIdAsync(id);
                if (entity == null) throw new KeyNotFoundException("Item category not found");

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
    }
}
