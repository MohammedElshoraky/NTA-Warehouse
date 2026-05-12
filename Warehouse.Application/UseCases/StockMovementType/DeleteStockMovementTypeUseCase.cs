using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.StockMovementType
{
    public class DeleteStockMovementTypeUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DeleteStockMovementTypeUseCase> _logger;

        public DeleteStockMovementTypeUseCase(IUnitOfWork unitOfWork, ILogger<DeleteStockMovementTypeUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> ExecuteAsync(int id)
        {
            try
            {
                var entity = await _unitOfWork.StockMovementTypes.GetByIdAsync(id);
                if (entity == null) return false;

                _unitOfWork.StockMovementTypes.Delete(entity);
                await _unitOfWork.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting stock movement type: {Id}", id);
                throw;
            }
        }
    }
}
