using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.User;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.User
{
    public class UpdateUserUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ILogger<UpdateUserUseCase> _logger;

        public UpdateUserUseCase(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IPasswordHasher passwordHasher,
            ILogger<UpdateUserUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _passwordHasher = passwordHasher;
            _logger = logger;
        }

        public async Task<UserDto> ExecuteAsync(int id, UpdateUserRequest request)
        {
            try
            {
                var entity = await _unitOfWork.Users.GetByIdAsync(id);
                if (entity == null) throw new KeyNotFoundException("User not found");

                // التحقق من تكرار اسم المستخدم
                if (!string.IsNullOrWhiteSpace(request.UserNmame) &&
                    request.UserNmame != entity.UserNmame &&
                    await _unitOfWork.Users.UsernameExistsAsync(request.UserNmame, id))
                {
                    throw new InvalidOperationException($"Username '{request.UserNmame}' already exists.");
                }

                // التحقق من تكرار البريد الإلكتروني
                if (!string.IsNullOrWhiteSpace(request.Email) &&
                    request.Email != entity.Email &&
                    await _unitOfWork.Users.EmailExistsAsync(request.Email, id))
                {
                    throw new InvalidOperationException($"Email '{request.Email}' already exists.");
                }

                // تشفير الباسورد إذا تم تغييره
                if (!string.IsNullOrWhiteSpace(request.Password))
                {
                    request.Password = _passwordHasher.HashPassword(request.Password);
                }

                _mapper.Map(request, entity);
                _unitOfWork.Users.Update(entity);
                await _unitOfWork.SaveChangesAsync();

                var updatedUser = await _unitOfWork.Users.GetByIdAsync(id);
                return _mapper.Map<UserDto>(updatedUser);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating user: {Id}", id);
                throw;
            }
        }
    }
}
