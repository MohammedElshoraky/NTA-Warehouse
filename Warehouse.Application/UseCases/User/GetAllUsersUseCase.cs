using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.User;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.User
{
    public class GetAllUsersUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<GetAllUsersUseCase> _logger;

        public GetAllUsersUseCase(IUnitOfWork unitOfWork, IMapper mapper, ILogger<GetAllUsersUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<List<UserDto>> ExecuteAsync()
        {
            try
            {
                var entities = await _unitOfWork.Users.GetAllAsync();
                entities = entities.Where(a => a.Activation != 0);
                return _mapper.Map<List<UserDto>>(entities);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all users");
                throw;
            }
        }
    }
}
