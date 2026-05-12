using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.ItemCategory;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.ItemCategory
{
    public class GetItemCategoryByIdUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<GetItemCategoryByIdUseCase> _logger;

        public GetItemCategoryByIdUseCase(IUnitOfWork unitOfWork, IMapper mapper, ILogger<GetItemCategoryByIdUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ItemCategoryDto?> ExecuteAsync(int id)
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
    }
}
