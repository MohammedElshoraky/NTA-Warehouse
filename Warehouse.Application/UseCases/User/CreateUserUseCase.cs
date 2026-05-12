using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.User;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.User
{
    public class CreateUserUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<CreateUserUseCase> _logger;
        private readonly IPasswordHasher _passwordHasher;

        public CreateUserUseCase(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<CreateUserUseCase> logger,
            IPasswordHasher passwordHasher)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
            _passwordHasher = passwordHasher;
        }

        public async Task<UserDto> ExecuteAsync(CreateUserRequest request)
        {
            try
            {
                if (await _unitOfWork.Users.UsernameExistsAsync(request.UserNmame))
                    throw new InvalidOperationException($"Username '{request.UserNmame}' already exists.");

                if (await _unitOfWork.Users.EmailExistsAsync(request.Email))
                    throw new InvalidOperationException($"Email '{request.Email}' already exists.");

                var entity = _mapper.Map<warehouse.Domain.Entities.User>(request);

                // 🔥 أهم سطر هنا
                entity.Password = _passwordHasher.HashPassword(request.Password);

                entity.CreatedAt = DateTime.UtcNow;
                entity.Activation = 1;

                await _unitOfWork.Users.AddAsync(entity);
                await _unitOfWork.SaveChangesAsync();

                var createdUser = await _unitOfWork.Users.GetByIdAsync(entity.Id);

                return _mapper.Map<UserDto>(createdUser);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in CreateUserUseCase");
                throw;
            }
        }
    }
}
