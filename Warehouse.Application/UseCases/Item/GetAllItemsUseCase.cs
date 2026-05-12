using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.Item;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.Item
{
    public class GetAllItemsUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<GetAllItemsUseCase> _logger;

        public GetAllItemsUseCase(IUnitOfWork unitOfWork, IMapper mapper, ILogger<GetAllItemsUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<List<ItemDto>> ExecuteAsync()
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
    }
}
