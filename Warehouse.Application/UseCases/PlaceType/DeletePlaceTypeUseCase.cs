using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.PlaceType
{
    public class DeletePlaceTypeUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DeletePlaceTypeUseCase> _logger;

        public DeletePlaceTypeUseCase(IUnitOfWork unitOfWork, ILogger<DeletePlaceTypeUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> ExecuteAsync(int id)
        {
            try
            {
                var entity = await _unitOfWork.PlaceTypes.GetByIdAsync(id);
                if (entity == null) return false;

                // Soft delete - set DeletedAt
                entity.DeletedAt = DateTime.Now;
                _unitOfWork.PlaceTypes.Update(entity);
                await _unitOfWork.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting place type: {Id}", id);
                throw;
            }
        }
    }
}
