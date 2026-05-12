using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.PlaceType;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.PlaceType
{
    public class CreatePlaceTypeUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<CreatePlaceTypeUseCase> _logger;

        public CreatePlaceTypeUseCase(IUnitOfWork unitOfWork, IMapper mapper, ILogger<CreatePlaceTypeUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<PlaceTypeDto> ExecuteAsync(CreatePlaceTypeRequest request)
        {
            try
            {
                // التحقق من وجود الاسم بالإنجليزية
                if (await _unitOfWork.PlaceTypes.NameEnExistsAsync(request.NameEn))
                {
                    throw new InvalidOperationException($"PlaceType with NameEn '{request.NameEn}' already exists.");
                }

                // التحقق من وجود الاسم بالعربية
                if (await _unitOfWork.PlaceTypes.NameArExistsAsync(request.NameAr))
                {
                    throw new InvalidOperationException($"PlaceType with NameAr '{request.NameAr}' already exists.");
                }

                var entity = _mapper.Map<warehouse.Domain.Entities.PlaceType>(request);
                await _unitOfWork.PlaceTypes.AddAsync(entity);
                await _unitOfWork.SaveChangesAsync();

                var createdPlaceType = await _unitOfWork.PlaceTypes.GetByIdAsync(Convert.ToInt32(entity.Id));
                return _mapper.Map<PlaceTypeDto>(createdPlaceType);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in CreatePlaceTypeUseCase");
                throw;
            }
        }
    }
}
