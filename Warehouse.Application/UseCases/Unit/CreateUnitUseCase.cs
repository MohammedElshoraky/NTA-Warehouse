using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.Unit;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.Unit
{
    public class CreateUnitUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<CreateUnitUseCase> _logger;

        public CreateUnitUseCase(IUnitOfWork unitOfWork, IMapper mapper, ILogger<CreateUnitUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<UnitDto> ExecuteAsync(CreateUnitRequest request)
        {
            try
            {
                if (await _unitOfWork.Units.CodeExistsAsync(request.Code))
                {
                    throw new InvalidOperationException($"Unit with code '{request.Code}' already exists.");
                }

                var entity = _mapper.Map<warehouse.Domain.Entities.Unit>(request);
                entity.Id = 0;
                await _unitOfWork.Units.AddAsync(entity);
                await _unitOfWork.SaveChangesAsync();

                var createdUnit = await _unitOfWork.Units.GetByIdAsync(entity.Id);
                return _mapper.Map<UnitDto>(createdUnit);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in CreateUnitUseCase");
                throw;
            }
        }
    }
}
