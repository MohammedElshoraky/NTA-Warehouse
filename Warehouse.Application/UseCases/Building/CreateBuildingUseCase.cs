using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.Building;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.Building
{
    public class CreateBuildingUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<CreateBuildingUseCase> _logger;

        public CreateBuildingUseCase(IUnitOfWork unitOfWork, IMapper mapper, ILogger<CreateBuildingUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<BuildingDto> ExecuteAsync(CreateBuildingRequest request)
        {
            try
            {
                // التحقق من وجود الاسم بالإنجليزية
                if (await _unitOfWork.Buildings.NameEnExistsAsync(request.NameEn))
                {
                    throw new InvalidOperationException($"Building with NameEn '{request.NameEn}' already exists.");
                }

                // التحقق من وجود الاسم بالعربية
                if (await _unitOfWork.Buildings.NameArExistsAsync(request.NameAr))
                {
                    throw new InvalidOperationException($"Building with NameAr '{request.NameAr}' already exists.");
                }

                var entity = _mapper.Map<warehouse.Domain.Entities.Building>(request);
                await _unitOfWork.Buildings.AddAsync(entity);
                await _unitOfWork.SaveChangesAsync();

                var createdBuilding = await _unitOfWork.Buildings.GetByIdAsync(Convert.ToInt32( entity.Id));
                return _mapper.Map<BuildingDto>(createdBuilding);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in CreateBuildingUseCase");
                throw;
            }
        }
    }
}
