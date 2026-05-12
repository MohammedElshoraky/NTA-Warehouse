using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.User;

namespace Warehouse.Application.Interfaces
{
    public interface IUserService
    {
        Task<List<UserDto>> GetAllAsync();
        Task<UserDto?> GetByIdAsync(int id);
        Task<UserDto?> GetByUsernameAsync(string username);
        Task<UserDto> CreateAsync(CreateUserRequest request);
        Task<UserDto?> UpdateAsync(int id, UpdateUserRequest request);
        Task<bool> DeleteAsync(int id);
        Task<bool> ToggleActiveAsync(int id, bool isActive);
        Task<LoginResponse> LoginAsync(LoginRequest request);
        Task<bool> ChangePasswordAsync(ChangePasswordRequest request);
        Task<bool> UsernameExistsAsync(string username, int? excludeId = null);
        Task<bool> EmailExistsAsync(string email, int? excludeId = null);
    }
}
