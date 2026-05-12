using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.Item;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.Item
{
    public class CreateItemUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<CreateItemUseCase> _logger;

        public CreateItemUseCase(IUnitOfWork unitOfWork, IMapper mapper, ILogger<CreateItemUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ItemDto> ExecuteAsync(CreateItemRequest request)
        {
            try
            {
                // التحقق من وجود الكود
                if (await _unitOfWork.Items.CodeExistsAsync(request.Code))
                {
                    throw new InvalidOperationException($"Item with code '{request.Code}' already exists.");
                }

                // التحقق من وجود الباركود (إذا كان موجوداً)
                if (!string.IsNullOrWhiteSpace(request.Barcode) &&
                    await _unitOfWork.Items.BarcodeExistsAsync(request.Barcode))
                {
                    throw new InvalidOperationException($"Item with barcode '{request.Barcode}' already exists.");
                }

                var entity = _mapper.Map<warehouse.Domain.Entities.Item>(request);
                await _unitOfWork.Items.AddAsync(entity);
                await _unitOfWork.SaveChangesAsync();

                // جلب الكيان مع العلاقات
                var createdItem = await _unitOfWork.Items.GetByIdAsync(entity.Id);
                return _mapper.Map<ItemDto>(createdItem);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in CreateItemUseCase");
                throw;
            }
        }
    }
}
