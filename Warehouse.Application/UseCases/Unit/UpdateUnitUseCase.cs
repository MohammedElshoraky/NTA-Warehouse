using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.Unit;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.Unit
{
    public class UpdateUnitUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<UpdateUnitUseCase> _logger;

        public UpdateUnitUseCase(IUnitOfWork unitOfWork, IMapper mapper, ILogger<UpdateUnitUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<UnitDto> ExecuteAsync(int id, UpdateUnitRequest request)
        {
            try
            {
                var entity = await _unitOfWork.Units.GetByIdAsync(id);
                if (entity == null) throw new KeyNotFoundException("Unit not found");

                if (!string.IsNullOrWhiteSpace(request.Code) &&
                    request.Code != entity.Code &&
                    await _unitOfWork.Units.CodeExistsAsync(request.Code, id))
                {
                    throw new InvalidOperationException($"Unit with code '{request.Code}' already exists.");
                }

                _mapper.Map(request, entity);
                _unitOfWork.Units.Update(entity);
                await _unitOfWork.SaveChangesAsync();

                var updatedUnit = await _unitOfWork.Units.GetByIdAsync(id);
                return _mapper.Map<UnitDto>(updatedUnit);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating unit: {Id}", id);
                throw;
            }
        }
    }
}
