using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.Unit;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.Unit
{
    public class GetUnitByIdUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<GetUnitByIdUseCase> _logger;

        public GetUnitByIdUseCase(IUnitOfWork unitOfWork, IMapper mapper, ILogger<GetUnitByIdUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<UnitDto?> ExecuteAsync(int id)
        {
            try
            {
                var entity = await _unitOfWork.Units.GetByIdAsync(id);
                if (entity == null) return null;

                var dto = _mapper.Map<UnitDto>(entity);
                dto.ItemsCount = await _unitOfWork.Units.GetItemsCountAsync(id);
                return dto;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting unit by id: {Id}", id);
                throw;
            }
        }
    }
}
