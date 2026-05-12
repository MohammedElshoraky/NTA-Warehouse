using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.Warehouse;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.Warehouse
{
    public class UpdateWarehouseUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UpdateWarehouseUseCase(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<WarehouseDto> ExecuteAsync(int id, UpdateWarehouseRequest request)
        {
            var entity = await _unitOfWork.Warehouses.GetByIdAsync(id);
            if (entity == null) throw new KeyNotFoundException("Warehouse not found");

            _mapper.Map(request, entity);
            _unitOfWork.Warehouses.Update(entity);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<WarehouseDto>(entity);
        }
    }
}