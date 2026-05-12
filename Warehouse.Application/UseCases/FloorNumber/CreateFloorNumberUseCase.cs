using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.FloorNumber;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.FloorNumber
{
    public class CreateFloorNumberUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<CreateFloorNumberUseCase> _logger;

        public CreateFloorNumberUseCase(IUnitOfWork unitOfWork, IMapper mapper, ILogger<CreateFloorNumberUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<FloorNumberDto> ExecuteAsync(CreateFloorNumberRequest request)
        {
            try
            {
                // التحقق من وجود الاسم بالإنجليزية
                if (await _unitOfWork.FloorNumbers.NameEnExistsAsync(request.NameEn))
                {
                    throw new InvalidOperationException($"FloorNumber with NameEn '{request.NameEn}' already exists.");
                }

                // التحقق من وجود الاسم بالعربية
                if (await _unitOfWork.FloorNumbers.NameArExistsAsync(request.NameAr))
                {
                    throw new InvalidOperationException($"FloorNumber with NameAr '{request.NameAr}' already exists.");
                }

                var entity = _mapper.Map<warehouse.Domain.Entities.FloorNumber>(request);
                await _unitOfWork.FloorNumbers.AddAsync(entity);
                await _unitOfWork.SaveChangesAsync();

                var createdFloorNumber = await _unitOfWork.FloorNumbers.GetByIdAsync(Convert.ToInt32( entity.Id));
                return _mapper.Map<FloorNumberDto>(createdFloorNumber);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in CreateFloorNumberUseCase");
                throw;
            }
        }
    }
}
