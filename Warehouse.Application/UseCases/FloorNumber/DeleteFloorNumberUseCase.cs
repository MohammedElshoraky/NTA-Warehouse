using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.FloorNumber
{
    public class DeleteFloorNumberUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DeleteFloorNumberUseCase> _logger;

        public DeleteFloorNumberUseCase(IUnitOfWork unitOfWork, ILogger<DeleteFloorNumberUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> ExecuteAsync(int id)
        {
            try
            {
                var entity = await _unitOfWork.FloorNumbers.GetByIdAsync(id);
                if (entity == null) return false;

                // Soft delete - set DeletedAt
                entity.DeletedAt = DateTime.Now;
                _unitOfWork.FloorNumbers.Update(entity);
                await _unitOfWork.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting floor number: {Id}", id);
                throw;
            }
        }
    }
}
