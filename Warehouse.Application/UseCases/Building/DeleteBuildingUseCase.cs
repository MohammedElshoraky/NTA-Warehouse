using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.Building
{
    public class DeleteBuildingUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DeleteBuildingUseCase> _logger;

        public DeleteBuildingUseCase(IUnitOfWork unitOfWork, ILogger<DeleteBuildingUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> ExecuteAsync(int id)
        {
            try
            {
                var entity = await _unitOfWork.Buildings.GetByIdAsync(id);
                if (entity == null) return false;

                // Soft delete - set DeletedAt
                entity.DeletedAt = DateTime.Now;
                _unitOfWork.Buildings.Update(entity);
                await _unitOfWork.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting building: {Id}", id);
                throw;
            }
        }
    }
}
