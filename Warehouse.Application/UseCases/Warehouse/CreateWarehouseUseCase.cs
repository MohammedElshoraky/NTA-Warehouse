using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using warehouse.Domain.Entities;
using Warehouse.Application.Contracts.Warehouse;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.Warehouse
{
    public class CreateWarehouseUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CreateWarehouseUseCase(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<WarehouseDto> ExecuteAsync(CreateWarehouseRequest request)
        {
            var entity = _mapper.Map<WarehouseEntity>(request);
            await _unitOfWork.Warehouses.AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<WarehouseDto>(entity);
        }
    }
}