using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.Item;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.Item
{
    public class GetItemByIdUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<GetItemByIdUseCase> _logger;

        public GetItemByIdUseCase(IUnitOfWork unitOfWork, IMapper mapper, ILogger<GetItemByIdUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ItemDto?> ExecuteAsync(int id)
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
    }
}
