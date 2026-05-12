using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.ItemCategory;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.ItemCategory
{
    public class GetItemCategoryByCodeUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<GetItemCategoryByCodeUseCase> _logger;

        public GetItemCategoryByCodeUseCase(IUnitOfWork unitOfWork, IMapper mapper, ILogger<GetItemCategoryByCodeUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ItemCategoryDto?> ExecuteAsync(string code)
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
    }
}
