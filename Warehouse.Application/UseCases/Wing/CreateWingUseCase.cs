using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.Wing;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.Wing
{
    public class CreateWingUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<CreateWingUseCase> _logger;

        public CreateWingUseCase(IUnitOfWork unitOfWork, IMapper mapper, ILogger<CreateWingUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<WingDto> ExecuteAsync(CreateWingRequest request)
        {
            try
            {
                // التحقق من وجود الاسم بالإنجليزية
                if (await _unitOfWork.Wings.NameEnExistsAsync(request.NameEn))
                {
                    throw new InvalidOperationException($"Wing with NameEn '{request.NameEn}' already exists.");
                }

                // التحقق من وجود الاسم بالعربية
                if (await _unitOfWork.Wings.NameArExistsAsync(request.NameAr))
                {
                    throw new InvalidOperationException($"Wing with NameAr '{request.NameAr}' already exists.");
                }

                var entity = _mapper.Map<warehouse.Domain.Entities.Wing>(request);
                await _unitOfWork.Wings.AddAsync(entity);
                await _unitOfWork.SaveChangesAsync();

                var createdWing = await _unitOfWork.Wings.GetByIdAsync(Convert.ToInt32(entity.Id));
                return _mapper.Map<WingDto>(createdWing);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in CreateWingUseCase");
                throw;
            }
        }
    }
}
