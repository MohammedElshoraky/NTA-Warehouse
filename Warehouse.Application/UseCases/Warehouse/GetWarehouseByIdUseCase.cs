using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.Warehouse;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.Warehouse
{
    public class GetWarehouseByIdUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetWarehouseByIdUseCase(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<WarehouseDto?> ExecuteAsync(int id)
        {
            var entity = await _unitOfWork.Warehouses.GetByIdAsync(id);
            return entity == null ? null : _mapper.Map<WarehouseDto>(entity);
        }
    }

}
