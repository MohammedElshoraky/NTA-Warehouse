using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.Item
{
    public class DeleteItemUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DeleteItemUseCase> _logger;

        public DeleteItemUseCase(IUnitOfWork unitOfWork, ILogger<DeleteItemUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> ExecuteAsync(int id)
        {
            try
            {
                var entity = await _unitOfWork.Items.GetByIdAsync(id);
                if (entity == null) return false;

                _unitOfWork.Items.Delete(entity);
                await _unitOfWork.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting item: {Id}", id);
                throw;
            }
        }
    }
}
