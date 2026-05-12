using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.Item;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.Item
{
    public class UpdateItemUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<UpdateItemUseCase> _logger;

        public UpdateItemUseCase(IUnitOfWork unitOfWork, IMapper mapper, ILogger<UpdateItemUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ItemDto> ExecuteAsync(int id, UpdateItemRequest request)
        {
            try
            {
                var entity = await _unitOfWork.Items.GetByIdAsync(id);
                if (entity == null) throw new KeyNotFoundException("Item not found");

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

                // جلب الكيان المحدث مع العلاقات
                var updatedItem = await _unitOfWork.Items.GetByIdAsync(id);
                return _mapper.Map<ItemDto>(updatedItem);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating item: {Id}", id);
                throw;
            }
        }
    }
}
