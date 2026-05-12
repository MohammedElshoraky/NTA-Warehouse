using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.Wing
{
    public class DeleteWingUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DeleteWingUseCase> _logger;

        public DeleteWingUseCase(IUnitOfWork unitOfWork, ILogger<DeleteWingUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> ExecuteAsync(int id)
        {
            try
            {
                var entity = await _unitOfWork.Wings.GetByIdAsync(id);
                if (entity == null) return false;

                // Soft delete - set DeletedAt
                entity.DeletedAt = DateTime.Now;
                _unitOfWork.Wings.Update(entity);
                await _unitOfWork.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting wing: {Id}", id);
                throw;
            }
        }
    }
}
