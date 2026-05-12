using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.StockMovement
{
    public class DeleteStockMovementUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DeleteStockMovementUseCase> _logger;

        public DeleteStockMovementUseCase(IUnitOfWork unitOfWork, ILogger<DeleteStockMovementUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> ExecuteAsync(long id)
        {
            try
            {
                var entity = await _unitOfWork.StockMovements.GetWithDetailsAsync(id);

                if (entity == null)
                {
                    _logger.LogWarning("Stock movement with id {Id} not found", id);
                    return false;
                }

                if (entity.IsPosted)
                    throw new InvalidOperationException($"Cannot delete posted stock movement '{entity.MovementNo}'.");

                foreach (var line in entity.StockMovementLines)
                {
                    _unitOfWork.StockMovementLines.Delete(line);
                }

                _unitOfWork.StockMovements.Delete(entity);

                await _unitOfWork.SaveChangesAsync();

                _logger.LogInformation("Deleted stock movement {MovementNo}", entity.MovementNo);

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting stock movement {Id}", id);
                throw;
            }
        }
    }
}
