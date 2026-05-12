using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.User;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.User
{
    public class LoginUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ILogger<LoginUseCase> _logger;

        public LoginUseCase(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IPasswordHasher passwordHasher,
            ILogger<LoginUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _passwordHasher = passwordHasher;
            _logger = logger;
        }

        public async Task<LoginResponse> ExecuteAsync(LoginRequest request)
        {
            try
            {
                // البحث عن المستخدم
                var user = await _unitOfWork.Users.GetActiveUserByUsernameAsync(request.Username);

                if (user == null)
                {
                    return new LoginResponse
                    {
                        Success = false,
                        Message = "Invalid username or password"
                    };
                }

                // التحقق من الباسورد
                if (!_passwordHasher.VerifyPassword(request.Password, user.Password ?? ""))
                {
                    return new LoginResponse
                    {
                        Success = false,
                        Message = "Invalid username or password"
                    };
                }

                if (user.Activation==0)
                {
                    return new LoginResponse
                    {
                        Success = false,
                        Message = "Invalid username or password or InActive User"
                    };
                }

                // تحديث آخر تسجيل دخول
                await _unitOfWork.Users.UpdateLastLoginAsync(user.Id);
                await _unitOfWork.SaveChangesAsync();

                // TODO: Generate JWT Token هنا يمكن إضافة توليد توكن

                return new LoginResponse
                {
                    Success = true,
                    Message = "Login successful",
                    Token = "generated-jwt-token", // استبدل بتوليد توكن حقيقي
                    User = _mapper.Map<UserDto>(user)
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in LoginUseCase");
                return new LoginResponse
                {
                    Success = false,
                    Message = "An error occurred during login"
                };
            }
        }
    }
}
