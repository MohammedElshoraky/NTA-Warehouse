using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.FloorNumber;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.FloorNumber
{
    public class GetAllFloorNumbersUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<GetAllFloorNumbersUseCase> _logger;

        public GetAllFloorNumbersUseCase(IUnitOfWork unitOfWork, IMapper mapper, ILogger<GetAllFloorNumbersUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<List<FloorNumberDto>> ExecuteAsync()
        {
            try
            {
                var entities = await _unitOfWork.FloorNumbers.GetAllAsync();
                return _mapper.Map<List<FloorNumberDto>>(entities);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all floor numbers");
                throw;
            }
        }
    }
}
