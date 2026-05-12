using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.FloorNumber;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.FloorNumber
{
    public class GetFloorNumberByIdUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<GetFloorNumberByIdUseCase> _logger;

        public GetFloorNumberByIdUseCase(IUnitOfWork unitOfWork, IMapper mapper, ILogger<GetFloorNumberByIdUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<FloorNumberDto?> ExecuteAsync(int id)
        {
            try
            {
                var entity = await _unitOfWork.FloorNumbers.GetByIdAsync(id);
                return entity == null ? null : _mapper.Map<FloorNumberDto>(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting floor number by id: {Id}", id);
                throw;
            }
        }
    }
}
