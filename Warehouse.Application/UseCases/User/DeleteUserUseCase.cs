using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.User
{
    public class DeleteUserUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DeleteUserUseCase> _logger;

        public DeleteUserUseCase(IUnitOfWork unitOfWork, ILogger<DeleteUserUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> ExecuteAsync(int id)
        {
            try
            {
                var entity = await _unitOfWork.Users.GetByIdAsync(id);
                if (entity == null) return false;

                // Soft delete
                entity.DeletedAt = DateTime.Now;
                entity.Activation = 0;

                _unitOfWork.Users.Update(entity);
                await _unitOfWork.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting user: {Id}", id);
                throw;
            }
        }
    }
}
