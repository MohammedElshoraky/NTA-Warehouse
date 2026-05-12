using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.ItemCategory;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.ItemCategory
{
    public class CreateItemCategoryUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<CreateItemCategoryUseCase> _logger;

        public CreateItemCategoryUseCase(IUnitOfWork unitOfWork, IMapper mapper, ILogger<CreateItemCategoryUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ItemCategoryDto> ExecuteAsync(CreateItemCategoryRequest request)
        {
            try
            {
                if (await _unitOfWork.ItemCategories.CodeExistsAsync(request.Code))
                {
                    throw new InvalidOperationException($"Item category with code '{request.Code}' already exists.");
                }

                var entity = _mapper.Map<warehouse.Domain.Entities.ItemCategory>(request);
                await _unitOfWork.ItemCategories.AddAsync(entity);
                await _unitOfWork.SaveChangesAsync();

                var createdCategory = await _unitOfWork.ItemCategories.GetByIdAsync(entity.Id);
                return _mapper.Map<ItemCategoryDto>(createdCategory);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in CreateItemCategoryUseCase");
                throw;
            }
        }
    }
}
