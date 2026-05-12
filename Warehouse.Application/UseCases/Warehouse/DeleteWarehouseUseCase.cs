using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.Warehouse
{
    public class DeleteWarehouseUseCase
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteWarehouseUseCase(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> ExecuteAsync(int id)
        {
            var entity = await _unitOfWork.Warehouses.GetByIdAsync(id);
            if (entity == null) return false;

            _unitOfWork.Warehouses.Delete(entity);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }
    }
}