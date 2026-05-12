using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.User;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.User
{
    public class ChangePasswordUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ILogger<ChangePasswordUseCase> _logger;

        public ChangePasswordUseCase(
            IUnitOfWork unitOfWork,
            IPasswordHasher passwordHasher,
            ILogger<ChangePasswordUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _passwordHasher = passwordHasher;
            _logger = logger;
        }

        public async Task<bool> ExecuteAsync(ChangePasswordRequest request)
        {
            try
            {
                var user = await _unitOfWork.Users.GetByIdAsync(request.UserId);

                if (user == null)
                {
                    throw new InvalidOperationException("User not found");
                }

                // التحقق من الباسورد الحالي
                if (!_passwordHasher.VerifyPassword(request.CurrentPassword, user.Password ?? ""))
                {
                    throw new InvalidOperationException("Current password is incorrect");
                }

                // تحديث الباسورد الجديد
                user.Password = _passwordHasher.HashPassword(request.NewPassword);
                user.UpdatedAt = DateTime.Now;

                _unitOfWork.Users.Update(user);
                await _unitOfWork.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error changing password for user: {UserId}", request.UserId);
                throw;
            }
        }
    }
}
