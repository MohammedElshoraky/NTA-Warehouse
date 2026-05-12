using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.Unit
{
    public class DeleteUnitUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DeleteUnitUseCase> _logger;

        public DeleteUnitUseCase(IUnitOfWork unitOfWork, ILogger<DeleteUnitUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> ExecuteAsync(int id)
        {
            try
            {
                var entity = await _unitOfWork.Units.GetByIdAsync(id);
                if (entity == null) return false;

                _unitOfWork.Units.Delete(entity);
                await _unitOfWork.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting unit: {Id}", id);
                throw;
            }
        }
    }
}
