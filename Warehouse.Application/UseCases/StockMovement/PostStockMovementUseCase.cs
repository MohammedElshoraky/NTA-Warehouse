using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.StockMovement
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

        public async Task<PostMovementResult> ExecuteWithResultAsync(long id)
        {
            try
            {
                var success = await _stockMovementService.PostMovementAsync(id);

                return new PostMovementResult
                {
                    Success = success,
                    Message = success ? "Movement posted successfully." : "Failed to post movement.",
                    MovementId = id,
                    Timestamp = DateTime.Now
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error posting stock movement: {Id}", id);

                return new PostMovementResult
                {
                    Success = false,
                    Message = $"Error: {ex.Message}",
                    MovementId = id,
                    Timestamp = DateTime.Now,
                    Error = ex.GetType().Name
                };
            }
        }
    }

    public class PostMovementResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public long MovementId { get; set; }
        public DateTime Timestamp { get; set; }
        public string? Error { get; set; }
        public bool? WasAlreadyPosted { get; set; }
    }
}
