using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases
{
    public class PostStockMovementUseCase
    {
        private readonly IStockMovementService _stockMovementService;
        private readonly ILogger<PostStockMovementUseCase> _logger;

        public PostStockMovementUseCase(
            IStockMovementService stockMovementService,
            ILogger<PostStockMovementUseCase> logger)
        {
            _stockMovementService = stockMovementService;
            _logger = logger;
        }

        public async Task<bool> ExecuteAsync(long id)
        {
            try
            {
                return await _stockMovementService.PostMovementAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in PostStockMovementUseCase for movement id: {Id}", id);
                throw;
            }
        }
    }
}
