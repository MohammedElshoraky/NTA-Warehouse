using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;
using Warehouse.Application.Contracts.StockMovement;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.StockMovement
{
    public class CreateStockMovementUseCase
    {
        private readonly IStockMovementService _stockMovementService;
        private readonly IStockMovementTypeService _stockMovementTypeService;
        private readonly ILogger<CreateStockMovementUseCase> _logger;

        public CreateStockMovementUseCase(
            IStockMovementService stockMovementService,
            IStockMovementTypeService stockMovementTypeService,
            ILogger<CreateStockMovementUseCase> logger)
        {
            _stockMovementService = stockMovementService;
            _stockMovementTypeService = stockMovementTypeService;
            _logger = logger;
        }
        public async Task<StockMovementDto> ExecuteAsync(CreateStockMovementRequest request)
        {
            try
            {
                _logger.LogInformation("Creating new stock movement with number: {MovementNo}", request.MovementNo);

                // التحقق الأساسي قبل التنفيذ
                ValidateRequest(request);

                // IStockMovementService.CreateAsync already handles transactions internally
                var result = await _stockMovementService.CreateAsync(request);

                _logger.LogInformation("Successfully created stock movement {MovementNo} with id {Id}",
                    result.MovementNo, result.Id);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating stock movement with number: {MovementNo}", request.MovementNo);
                throw;
            }
        }

        public async Task<CreateMovementResult> ExecuteWithValidationAsync(CreateStockMovementRequest request)
        {
            try
            {
                _logger.LogDebug("Creating stock movement with full validation for number: {MovementNo}", request.MovementNo);

                // التحقق المكثف من البيانات
                var validationResult = await ValidateRequestCompletely(request);
                if (!validationResult.IsValid)
                {
                    return new CreateMovementResult
                    {
                        Success = false,
                        Message = validationResult.Message,
                        Errors = validationResult.Errors,
                        MovementNo = request.MovementNo
                    };
                }

                // تنفيذ الإنشاء
                var dto = await _stockMovementService.CreateAsync(request);

                _logger.LogInformation("Successfully created and validated stock movement {MovementNo}", dto.MovementNo);

                return new CreateMovementResult
                {
                    Success = true,
                    Message = "Stock movement created successfully.",
                    StockMovement = dto,
                    MovementNo = dto.MovementNo,
                    MovementId = dto.Id
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in ExecuteWithValidationAsync for movement: {MovementNo}", request.MovementNo);

                return new CreateMovementResult
                {
                    Success = false,
                    Message = $"Error: {ex.Message}",
                    MovementNo = request.MovementNo,
                    Error = ex.GetType().Name
                };
            }
        }

        public async Task<ValidationResult> ValidateMovementAsync(CreateStockMovementRequest request)
        {
            try
            {
                var errors = new List<string>();

                // التحقق من رقم الحركة
                if (string.IsNullOrWhiteSpace(request.MovementNo))
                {
                    errors.Add("Movement number is required.");
                }
                else if (request.MovementNo.Length > 50)
                {
                    errors.Add("Movement number cannot exceed 50 characters.");
                }
                else if (await _stockMovementService.MovementNoExistsAsync(request.MovementNo))
                {
                    errors.Add($"Movement number '{request.MovementNo}' already exists.");
                }

                // التحقق من نوع الحركة
                if (request.MovementTypeId <= 0)
                {
                    errors.Add("Valid movement type is required.");
                }

                // التحقق من تاريخ الحركة
                if (request.MovementDate > DateTime.Now.AddDays(1)) // لا يمكن إنشاء حركة في المستقبل البعيد
                {
                    errors.Add("Movement date cannot be in the far future.");
                }

                // التحقق من الخطوط
                if (request.Lines == null || !request.Lines.Any())
                {
                    errors.Add("At least one movement line is required.");
                }
                else
                {
                    // التحقق من كل خط
                    for (int i = 0; i < request.Lines.Count; i++)
                    {
                        var line = request.Lines[i];
                        var lineNumber = i + 1;

                        if (line.ItemId <= 0)
                        {
                            errors.Add($"Line {lineNumber}: Valid item is required.");
                        }

                        if (line.UnitId <= 0)
                        {
                            errors.Add($"Line {lineNumber}: Valid unit is required.");
                        }

                        if (line.Quantity <= 0)
                        {
                            errors.Add($"Line {lineNumber}: Quantity must be greater than zero.");
                        }
                    }
                }

                // التحقق من المخازن بناءً على نوع الحركة (إذا كان معروفاً)
                if (request.MovementTypeId > 0)
                {
                    var movementType = await _stockMovementTypeService.GetByIdAsync(request.MovementTypeId);
                    if (movementType != null)
                    {
                        switch (movementType.Direction)
                        {
                            case 1: // دخول
                                if (!request.ToWarehouseId.HasValue)
                                    errors.Add("To warehouse is required for IN movement type.");
                                break;
                            case 2: // خروج
                                if (!request.FromWarehouseId.HasValue)
                                    errors.Add("From warehouse is required for OUT movement type.");
                                break;
                            case 3: // تحويل
                                if (!request.FromWarehouseId.HasValue || !request.ToWarehouseId.HasValue)
                                    errors.Add("Both from and to warehouses are required for TRANSFER movement type.");
                                break;
                        }
                    }
                }

                return new ValidationResult
                {
                    IsValid = !errors.Any(),
                    Errors = errors,
                    Message = errors.Any() ? "Validation failed" : "Validation passed"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error validating stock movement request");
                return new ValidationResult
                {
                    IsValid = false,
                    Message = $"Validation error: {ex.Message}",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        private void ValidateRequest(CreateStockMovementRequest request)
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request));

            if (string.IsNullOrWhiteSpace(request.MovementNo))
                throw new ArgumentException("Movement number is required.");

            if (request.MovementTypeId <= 0)
                throw new ArgumentException("Valid movement type is required.");

            if (request.Lines == null || !request.Lines.Any())
                throw new ArgumentException("At least one movement line is required.");
        }

        private async Task<ValidationResult> ValidateRequestCompletely(CreateStockMovementRequest request)
        {
            var validationResult = await ValidateMovementAsync(request);

            if (validationResult.IsValid)
            {
                // تحقق إضافي من توفر المخزون إذا لزم الأمر
                if (request.FromWarehouseId.HasValue)
                {
                    var stockCheckResult = await CheckStockAvailabilityAsync(request);
                    if (!stockCheckResult.IsAvailable)
                    {
                        validationResult.IsValid = false;
                        validationResult.Errors.AddRange(stockCheckResult.Errors);
                        validationResult.Message = "Stock availability check failed.";
                    }
                }
            }

            return validationResult;
        }

        private async Task<StockAvailabilityResult> CheckStockAvailabilityAsync(CreateStockMovementRequest request)
        {
            var result = new StockAvailabilityResult { IsAvailable = true };

            foreach (var line in request.Lines)
            {
                // هنا يمكنك إضافة منطق التحقق من توفر المخزون
                // هذه مجرد مثال:
                /*
                var availableStock = await _stockService.GetAvailableStockAsync(
                    request.FromWarehouseId.Value, 
                    line.ItemId);
                
                if (availableStock < line.Quantity)
                {
                    result.IsAvailable = false;
                    result.Errors.Add($"Insufficient stock for item {line.ItemId}. Available: {availableStock}, Required: {line.Quantity}");
                }
                */
            }

            return result;
        }

        public async Task<StockMovementDto> CreateWithAutoNumberAsync(CreateStockMovementRequest request)
        {
            try
            {
                // إنشاء رقم حركة تلقائي إذا لم يكن موجوداً
                if (string.IsNullOrWhiteSpace(request.MovementNo))
                {
                    request.MovementNo = await GenerateMovementNumberInternalAsync();
                    _logger.LogDebug("Generated auto movement number: {MovementNo}", request.MovementNo);
                }

                return await ExecuteAsync(request);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating stock movement with auto number");
                throw;
            }
        }

        // Internal generator used by the use case. Exposed via public wrapper below.
        private async Task<string> GenerateMovementNumberInternalAsync()
        {
            // توليد رقم حركة فريد
            var prefix = "MOV";
            var datePart = DateTime.Now.ToString("yyyyMMdd");
            var sequence = await GetNextSequenceNumberAsync(datePart);

            return $"{prefix}-{datePart}-{sequence:D4}";
        }

        // Public wrapper to allow UI to request a generated movement number without creating the record
        public async Task<string> GenerateMovementNumberAsync()
        {
            try
            {
                return await GenerateMovementNumberInternalAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating movement number");
                throw;
            }
        }

        private async Task<int> GetNextSequenceNumberAsync(string datePart)
        {
            // احصل على آخر رقم تسلسلي لهذا التاريخ
            var todayMovements = await _stockMovementService.GetByDateRangeAsync(
                DateTime.Now.Date,
                DateTime.Now.Date.AddDays(1).AddTicks(-1));

            var sequence = todayMovements.Count + 1;

            // تأكد من عدم تكرار الرقم
            var proposedNumber = $"MOV-{datePart}-{sequence:D4}";
            while (await _stockMovementService.MovementNoExistsAsync(proposedNumber))
            {
                sequence++;
                proposedNumber = $"MOV-{datePart}-{sequence:D4}";
            }

            return sequence;
        }
    }

    public class CreateMovementResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public StockMovementDto? StockMovement { get; set; }
        public string? MovementNo { get; set; }
        public long? MovementId { get; set; }
        public List<string> Errors { get; set; } = new List<string>();
        public string? Error { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.Now;
        public bool? RequiresApproval { get; set; }
    }

    public class ValidationResult
    {
        public bool IsValid { get; set; }
        public string Message { get; set; } = string.Empty;
        public List<string> Errors { get; set; } = new List<string>();
    }

    public class StockAvailabilityResult
    {
        public bool IsAvailable { get; set; }
        public List<string> Errors { get; set; } = new List<string>();
        public Dictionary<int, decimal> ItemAvailability { get; set; } = new Dictionary<int, decimal>();
    }
}