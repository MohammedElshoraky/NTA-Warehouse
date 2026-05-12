using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.User;
using Warehouse.Application.Interfaces;

namespace warehouse.Infrastructure.Persistence.Services
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ILogger<UserService> _logger;

        public UserService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IPasswordHasher passwordHasher,
            ILogger<UserService> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _passwordHasher = passwordHasher;
            _logger = logger;
        }

        public async Task<List<UserDto>> GetAllAsync()
        {
            try
            {
                var entities = await _unitOfWork.Users.GetAllAsync();
                return _mapper.Map<List<UserDto>>(entities);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all users");
                throw;
            }
        }

        public async Task<UserDto?> GetByIdAsync(int id)
        {
            try
            {
                var entity = await _unitOfWork.Users.GetByIdAsync(id);
                return entity == null ? null : _mapper.Map<UserDto>(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user by id: {Id}", id);
                throw;
            }
        }

        public async Task<UserDto?> GetByUsernameAsync(string username)
        {
            try
            {
                var entity = await _unitOfWork.Users.GetByUsernameAsync(username);
                return entity == null ? null : _mapper.Map<UserDto>(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user by username: {Username}", username);
                throw;
            }
        }

        public async Task<UserDto> CreateAsync(CreateUserRequest request)
        {
            try
            {
                if (await _unitOfWork.Users.UsernameExistsAsync(request.UserNmame))
                {
                    throw new InvalidOperationException($"Username '{request.UserNmame}' already exists.");
                }

                if (await _unitOfWork.Users.EmailExistsAsync(request.Email))
                {
                    throw new InvalidOperationException($"Email '{request.Email}' already exists.");
                }

                var entity = _mapper.Map<warehouse.Domain.Entities.User>(request);
                await _unitOfWork.Users.AddAsync(entity);
                await _unitOfWork.SaveChangesAsync();

                return await GetByIdAsync(entity.Id) ??
                       throw new Exception("Failed to retrieve created user");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating user");
                throw;
            }
        }

        public async Task<UserDto?> UpdateAsync(int id, UpdateUserRequest request)
        {
            try
            {
                var entity = await _unitOfWork.Users.GetByIdAsync(id);
                if (entity == null) return null;

                if (!string.IsNullOrWhiteSpace(request.UserNmame) &&
                    request.UserNmame != entity.UserNmame &&
                    await _unitOfWork.Users.UsernameExistsAsync(request.UserNmame, id))
                {
                    throw new InvalidOperationException($"Username '{request.UserNmame}' already exists.");
                }

                if (!string.IsNullOrWhiteSpace(request.Email) &&
                    request.Email != entity.Email &&
                    await _unitOfWork.Users.EmailExistsAsync(request.Email, id))
                {
                    throw new InvalidOperationException($"Email '{request.Email}' already exists.");
                }

                if (!string.IsNullOrWhiteSpace(request.Password))
                {
                    request.Password = _passwordHasher.HashPassword(request.Password);
                }

                _mapper.Map(request, entity);
                _unitOfWork.Users.Update(entity);
                await _unitOfWork.SaveChangesAsync();

                return await GetByIdAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating user: {Id}", id);
                throw;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var entity = await _unitOfWork.Users.GetByIdAsync(id);
                if (entity == null) return false;

                entity.DeletedAt = DateTime.Now;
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

        public async Task<bool> ToggleActiveAsync(int id, bool isActive)
        {
            try
            {
                var entity = await _unitOfWork.Users.GetByIdAsync(id);
                if (entity == null) return false;

                entity.Activation = isActive ? (byte)1 : (byte)0;
                _unitOfWork.Users.Update(entity);
                await _unitOfWork.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error toggling active status for user: {Id}", id);
                throw;
            }
        }

        public async Task<LoginResponse> LoginAsync(LoginRequest request)
        {
            try
            {
                var user = await _unitOfWork.Users.GetActiveUserByUsernameAsync(request.Username);

                if (user == null)
                {
                    return new LoginResponse { Success = false, Message = "Invalid username or password" };
                }

                if (!_passwordHasher.VerifyPassword(request.Password, user.Password ?? ""))
                {
                    return new LoginResponse { Success = false, Message = "Invalid username or password" };
                }

                await _unitOfWork.Users.UpdateLastLoginAsync(user.Id);
                await _unitOfWork.SaveChangesAsync();

                return new LoginResponse
                {
                    Success = true,
                    Message = "Login successful",
                    User = _mapper.Map<UserDto>(user)
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during login");
                return new LoginResponse { Success = false, Message = "An error occurred during login" };
            }
        }

        public async Task<bool> ChangePasswordAsync(ChangePasswordRequest request)
        {
            try
            {
                var user = await _unitOfWork.Users.GetByIdAsync(request.UserId);
                if (user == null) return false;

                if (!_passwordHasher.VerifyPassword(request.CurrentPassword, user.Password ?? ""))
                {
                    throw new InvalidOperationException("Current password is incorrect");
                }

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

        public async Task<bool> UsernameExistsAsync(string username, int? excludeId = null)
        {
            return await _unitOfWork.Users.UsernameExistsAsync(username, excludeId);
        }

        public async Task<bool> EmailExistsAsync(string email, int? excludeId = null)
        {
            return await _unitOfWork.Users.EmailExistsAsync(email, excludeId);
        }
    }
}
