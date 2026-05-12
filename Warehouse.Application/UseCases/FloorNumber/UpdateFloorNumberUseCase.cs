using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.FloorNumber;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.FloorNumber
{
    public class UpdateFloorNumberUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<UpdateFloorNumberUseCase> _logger;

        public UpdateFloorNumberUseCase(IUnitOfWork unitOfWork, IMapper mapper, ILogger<UpdateFloorNumberUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<FloorNumberDto> ExecuteAsync(int id, UpdateFloorNumberRequest request)
        {
            try
            {
                var entity = await _unitOfWork.FloorNumbers.GetByIdAsync(id);
                if (entity == null) throw new KeyNotFoundException("FloorNumber not found");

                // التحقق من تكرار الاسم بالإنجليزية
                if (!string.IsNullOrWhiteSpace(request.NameEn) &&
                    request.NameEn != entity.NameEn &&
                    await _unitOfWork.FloorNumbers.NameEnExistsAsync(request.NameEn, id))
                {
                    throw new InvalidOperationException($"FloorNumber with NameEn '{request.NameEn}' already exists.");
                }

                // التحقق من تكرار الاسم بالعربية
                if (!string.IsNullOrWhiteSpace(request.NameAr) &&
                    request.NameAr != entity.NameAr &&
                    await _unitOfWork.FloorNumbers.NameArExistsAsync(request.NameAr, id))
                {
                    throw new InvalidOperationException($"FloorNumber with NameAr '{request.NameAr}' already exists.");
                }

                _mapper.Map(request, entity);
                _unitOfWork.FloorNumbers.Update(entity);
                await _unitOfWork.SaveChangesAsync();

                var updatedFloorNumber = await _unitOfWork.FloorNumbers.GetByIdAsync(id);
                return _mapper.Map<FloorNumberDto>(updatedFloorNumber);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating floor number: {Id}", id);
                throw;
            }
        }
    }
}
