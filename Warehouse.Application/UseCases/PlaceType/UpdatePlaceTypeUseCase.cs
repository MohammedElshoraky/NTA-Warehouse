using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.PlaceType;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.PlaceType
{
    public class UpdatePlaceTypeUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<UpdatePlaceTypeUseCase> _logger;

        public UpdatePlaceTypeUseCase(IUnitOfWork unitOfWork, IMapper mapper, ILogger<UpdatePlaceTypeUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<PlaceTypeDto> ExecuteAsync(int id, UpdatePlaceTypeRequest request)
        {
            try
            {
                var entity = await _unitOfWork.PlaceTypes.GetByIdAsync(id);
                if (entity == null) throw new KeyNotFoundException("PlaceType not found");

                // التحقق من تكرار الاسم بالإنجليزية
                if (!string.IsNullOrWhiteSpace(request.NameEn) &&
                    request.NameEn != entity.NameEn &&
                    await _unitOfWork.PlaceTypes.NameEnExistsAsync(request.NameEn, id))
                {
                    throw new InvalidOperationException($"PlaceType with NameEn '{request.NameEn}' already exists.");
                }

                // التحقق من تكرار الاسم بالعربية
                if (!string.IsNullOrWhiteSpace(request.NameAr) &&
                    request.NameAr != entity.NameAr &&
                    await _unitOfWork.PlaceTypes.NameArExistsAsync(request.NameAr, id))
                {
                    throw new InvalidOperationException($"PlaceType with NameAr '{request.NameAr}' already exists.");
                }

                _mapper.Map(request, entity);
                _unitOfWork.PlaceTypes.Update(entity);
                await _unitOfWork.SaveChangesAsync();

                var updatedPlaceType = await _unitOfWork.PlaceTypes.GetByIdAsync(id);
                return _mapper.Map<PlaceTypeDto>(updatedPlaceType);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating place type: {Id}", id);
                throw;
            }
        }
    }
}
