using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.Place
{
    public class DeletePlaceUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DeletePlaceUseCase> _logger;

        public DeletePlaceUseCase(IUnitOfWork unitOfWork, ILogger<DeletePlaceUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> ExecuteAsync(int id)
        {
            try
            {
                var entity = await _unitOfWork.Places.GetByIdAsync(id);
                if (entity == null) return false;

                // Soft delete - set DeletedAt
                entity.DeletedAt = DateTime.Now;
                _unitOfWork.Places.Update(entity);
                await _unitOfWork.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting place: {Id}", id);
                throw;
            }
        }
    }
}
