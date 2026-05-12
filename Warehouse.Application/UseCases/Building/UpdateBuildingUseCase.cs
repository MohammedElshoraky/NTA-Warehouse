using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.Building;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.Building
{
    public class UpdateBuildingUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<UpdateBuildingUseCase> _logger;

        public UpdateBuildingUseCase(IUnitOfWork unitOfWork, IMapper mapper, ILogger<UpdateBuildingUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<BuildingDto> ExecuteAsync(int id, UpdateBuildingRequest request)
        {
            try
            {
                var entity = await _unitOfWork.Buildings.GetByIdAsync(id);
                if (entity == null) throw new KeyNotFoundException("Building not found");

                // التحقق من تكرار الاسم بالإنجليزية
                if (!string.IsNullOrWhiteSpace(request.NameEn) &&
                    request.NameEn != entity.NameEn &&
                    await _unitOfWork.Buildings.NameEnExistsAsync(request.NameEn, id))
                {
                    throw new InvalidOperationException($"Building with NameEn '{request.NameEn}' already exists.");
                }

                // التحقق من تكرار الاسم بالعربية
                if (!string.IsNullOrWhiteSpace(request.NameAr) &&
                    request.NameAr != entity.NameAr &&
                    await _unitOfWork.Buildings.NameArExistsAsync(request.NameAr, id))
                {
                    throw new InvalidOperationException($"Building with NameAr '{request.NameAr}' already exists.");
                }

                _mapper.Map(request, entity);
                _unitOfWork.Buildings.Update(entity);
                await _unitOfWork.SaveChangesAsync();

                var updatedBuilding = await _unitOfWork.Buildings.GetByIdAsync(id);
                return _mapper.Map<BuildingDto>(updatedBuilding);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating building: {Id}", id);
                throw;
            }
        }
    }
}
