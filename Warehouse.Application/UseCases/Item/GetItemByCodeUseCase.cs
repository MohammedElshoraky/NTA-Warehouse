using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.Item;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.Item
{
    public class GetItemByCodeUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<GetItemByCodeUseCase> _logger;

        public GetItemByCodeUseCase(IUnitOfWork unitOfWork, IMapper mapper, ILogger<GetItemByCodeUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ItemDto?> ExecuteAsync(string code)
        {
            try
            {
                var entity = await _unitOfWork.Items.GetByCodeAsync(code);
                return entity == null ? null : _mapper.Map<ItemDto>(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting item by code: {Code}", code);
                throw;
            }
        }
    }
}
