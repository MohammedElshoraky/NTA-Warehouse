using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.Unit;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.Unit
{
    public class GetUnitByCodeUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<GetUnitByCodeUseCase> _logger;

        public GetUnitByCodeUseCase(IUnitOfWork unitOfWork, IMapper mapper, ILogger<GetUnitByCodeUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<UnitDto?> ExecuteAsync(string code)
        {
            try
            {
                var entity = await _unitOfWork.Units.GetByCodeAsync(code);
                if (entity == null) return null;

                var dto = _mapper.Map<UnitDto>(entity);
                dto.ItemsCount = await _unitOfWork.Units.GetItemsCountAsync(entity.Id);
                return dto;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting unit by code: {Code}", code);
                throw;
            }
        }
    }
}
