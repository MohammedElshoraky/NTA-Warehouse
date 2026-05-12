using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.Warehouse;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.Warehouse
{
    public class GetAllWarehousesUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllWarehousesUseCase(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<List<WarehouseDto>> ExecuteAsync()
        {
            var entities = await _unitOfWork.Warehouses.GetAllAsync();
            return _mapper.Map<List<WarehouseDto>>(entities);
        }
    }
}
