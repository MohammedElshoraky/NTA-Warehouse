using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.Wing;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.Wing
{
    public class GetWingByIdUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<GetWingByIdUseCase> _logger;

        public GetWingByIdUseCase(IUnitOfWork unitOfWork, IMapper mapper, ILogger<GetWingByIdUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<WingDto?> ExecuteAsync(int id)
        {
            try
            {
                var entity = await _unitOfWork.Wings.GetByIdAsync(id);
                return entity == null ? null : _mapper.Map<WingDto>(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting wing by id: {Id}", id);
                throw;
            }
        }
    }
}
