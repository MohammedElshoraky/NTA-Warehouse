using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.Wing;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.Wing
{
    public class GetAllWingsUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<GetAllWingsUseCase> _logger;

        public GetAllWingsUseCase(IUnitOfWork unitOfWork, IMapper mapper, ILogger<GetAllWingsUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<List<WingDto>> ExecuteAsync()
        {
            try
            {
                var entities = await _unitOfWork.Wings.GetAllAsync();
                return _mapper.Map<List<WingDto>>(entities);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all wings");
                throw;
            }
        }
    }
}
