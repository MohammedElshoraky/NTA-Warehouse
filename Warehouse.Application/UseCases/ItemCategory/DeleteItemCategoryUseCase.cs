using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.ItemCategory
{
    public class DeleteItemCategoryUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DeleteItemCategoryUseCase> _logger;

        public DeleteItemCategoryUseCase(IUnitOfWork unitOfWork, ILogger<DeleteItemCategoryUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> ExecuteAsync(int id)
        {
            try
            {
                var entity = await _unitOfWork.ItemCategories.GetByIdAsync(id);
                if (entity == null) return false;

                _unitOfWork.ItemCategories.Delete(entity);
                await _unitOfWork.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting item category: {Id}", id);
                throw;
            }
        }
    }
}
