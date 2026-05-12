using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.Wing;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.Wing
{
    public class UpdateWingUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<UpdateWingUseCase> _logger;

        public UpdateWingUseCase(IUnitOfWork unitOfWork, IMapper mapper, ILogger<UpdateWingUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<WingDto> ExecuteAsync(int id, UpdateWingRequest request)
        {
            try
            {
                var entity = await _unitOfWork.Wings.GetByIdAsync(id);
                if (entity == null) throw new KeyNotFoundException("Wing not found");

                // التحقق من تكرار الاسم بالإنجليزية
                if (!string.IsNullOrWhiteSpace(request.NameEn) &&
                    request.NameEn != entity.NameEn &&
                    await _unitOfWork.Wings.NameEnExistsAsync(request.NameEn, id))
                {
                    throw new InvalidOperationException($"Wing with NameEn '{request.NameEn}' already exists.");
                }

                // التحقق من تكرار الاسم بالعربية
                if (!string.IsNullOrWhiteSpace(request.NameAr) &&
                    request.NameAr != entity.NameAr &&
                    await _unitOfWork.Wings.NameArExistsAsync(request.NameAr, id))
                {
                    throw new InvalidOperationException($"Wing with NameAr '{request.NameAr}' already exists.");
                }

                _mapper.Map(request, entity);
                _unitOfWork.Wings.Update(entity);
                await _unitOfWork.SaveChangesAsync();

                var updatedWing = await _unitOfWork.Wings.GetByIdAsync(id);
                return _mapper.Map<WingDto>(updatedWing);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating wing: {Id}", id);
                throw;
            }
        }
    }
}
