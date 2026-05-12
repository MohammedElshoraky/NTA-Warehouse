using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.User;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.User
{
    public class GetUserByIdUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<GetUserByIdUseCase> _logger;

        public GetUserByIdUseCase(IUnitOfWork unitOfWork, IMapper mapper, ILogger<GetUserByIdUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<UserDto?> ExecuteAsync(int id)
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
    }
}
