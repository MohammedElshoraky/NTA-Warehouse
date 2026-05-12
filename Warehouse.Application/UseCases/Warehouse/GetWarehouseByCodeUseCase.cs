using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.Warehouse;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.Warehouse
{
    public class GetWarehouseByCodeUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetWarehouseByCodeUseCase(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<WarehouseDto?> ExecuteAsync(string code)
        {
            var entity = await _unitOfWork.Warehouses.GetByCodeAsync(code);
            return entity == null ? null : _mapper.Map<WarehouseDto>(entity);
        }
    }
}
