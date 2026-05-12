using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.ItemCategory;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.ItemCategory
{
    public class GetAllItemCategoriesUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<GetAllItemCategoriesUseCase> _logger;

        public GetAllItemCategoriesUseCase(IUnitOfWork unitOfWork, IMapper mapper, ILogger<GetAllItemCategoriesUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<List<ItemCategoryDto>> ExecuteAsync()
        {
            try
            {
                var entities = await _unitOfWork.ItemCategories.GetAllAsync();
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
                _logger.LogError(ex, "Error getting all item categories");
                throw;
            }
        }
    }
}
