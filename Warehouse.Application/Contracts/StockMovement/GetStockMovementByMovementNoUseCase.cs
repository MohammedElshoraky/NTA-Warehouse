using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.Contracts.StockMovement
{
    public class GetStockMovementByMovementNoUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<GetStockMovementByMovementNoUseCase> _logger;

        public GetStockMovementByMovementNoUseCase(IUnitOfWork unitOfWork, IMapper mapper, ILogger<GetStockMovementByMovementNoUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<StockMovementDto?> ExecuteAsync(string movementNo)
        {
            try
            {
                _logger.LogDebug("Fetching stock movement with movement number: {MovementNo}", movementNo);

                if (string.IsNullOrWhiteSpace(movementNo))
                {
                    throw new ArgumentException("Movement number cannot be empty.", nameof(movementNo));
                }

                // جلب الحركة برقم الحركة
                var entity = await _unitOfWork.StockMovements.GetByMovementNoAsync(movementNo.Trim());

                if (entity == null)
                {
                    _logger.LogWarning("Stock movement with movement number {MovementNo} not found", movementNo);
                    return null;
                }

                _logger.LogDebug("Successfully retrieved stock movement {MovementNo} with id {Id}",
                    entity.MovementNo, entity.Id);

                // تحويل إلى DTO
                var dto = _mapper.Map<StockMovementDto>(entity);

                // حساب الإحصائيات الإضافية
                await CalculateAdditionalStatistics(dto, entity);

                return dto;
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Invalid argument for movement number");
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting stock movement by movement number: {MovementNo}", movementNo);
                throw;
            }
        }

        public async Task<StockMovementDetailsDto?> ExecuteWithDetailsAsync(string movementNo)
        {
            try
            {
                _logger.LogDebug("Fetching stock movement with full details for movement number: {MovementNo}", movementNo);

                if (string.IsNullOrWhiteSpace(movementNo))
                {
                    throw new ArgumentException("Movement number cannot be empty.", nameof(movementNo));
                }

                var entity = await _unitOfWork.StockMovements.GetByMovementNoAsync(movementNo.Trim());

                if (entity == null)
                {
                    return null;
                }

                var dto = _mapper.Map<StockMovementDetailsDto>(entity);

                // إضافة معلومات إضافية أكثر تفصيلاً
                await EnrichWithAdditionalDetails(dto, entity);

                _logger.LogDebug("Successfully retrieved full details for stock movement {MovementNo}", dto.MovementNo);

                return dto;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting stock movement with details by movement number: {MovementNo}", movementNo);
                throw;
            }
        }

        public async Task<StockMovementSummaryDto?> GetSummaryAsync(string movementNo)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(movementNo))
                {
                    throw new ArgumentException("Movement number cannot be empty.", nameof(movementNo));
                }

                var entity = await _unitOfWork.StockMovements.GetByMovementNoAsync(movementNo.Trim());

                if (entity == null)
                {
                    return null;
                }

                var summary = new StockMovementSummaryDto
                {
                    Id = entity.Id,
                    MovementNo = entity.MovementNo,
                    MovementTypeName = entity.MovementType?.Name ?? "غير معروف",
                    MovementDate = entity.MovementDate,
                    FromWarehouseName = entity.FromWarehouse?.Name,
                    ToWarehouseName = entity.ToWarehouse?.Name,
                    ReferenceNo = entity.ReferenceNo,
                    IsPosted = entity.IsPosted,
                    CreatedAt = entity.CreatedAt,
                    TotalLines = entity.StockMovementLines.Count,
                    TotalQuantity = entity.StockMovementLines.Sum(l => l.Quantity),
                    TotalCost = entity.StockMovementLines.Sum(l => l.Quantity * (l.UnitCost ?? 0)),
                    ItemsCount = entity.StockMovementLines.Select(l => l.ItemId).Distinct().Count()
                };

                _logger.LogDebug("Generated summary for stock movement {MovementNo}", movementNo);

                return summary;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting stock movement summary by movement number: {MovementNo}", movementNo);
                throw;
            }
        }

        public async Task<MovementNoValidationResult> ValidateMovementNoAsync(string movementNo)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(movementNo))
                {
                    return new MovementNoValidationResult
                    {
                        IsValid = false,
                        Message = "Movement number cannot be empty."
                    };
                }

                var trimmedNo = movementNo.Trim();

                // التحقق من الطول
                if (trimmedNo.Length > 50)
                {
                    return new MovementNoValidationResult
                    {
                        IsValid = false,
                        Message = "Movement number cannot exceed 50 characters."
                    };
                }

                // التحقق من التنسيق (يمكن تعديله حسب احتياجاتك)
                if (!System.Text.RegularExpressions.Regex.IsMatch(trimmedNo, @"^[A-Za-z0-9\-_/]+$"))
                {
                    return new MovementNoValidationResult
                    {
                        IsValid = false,
                        Message = "Movement number can only contain letters, numbers, hyphens, underscores, and slashes."
                    };
                }

                // التحقق من التكرار
                var exists = await _unitOfWork.StockMovements.MovementNoExistsAsync(trimmedNo);

                return new MovementNoValidationResult
                {
                    IsValid = !exists,
                    Exists = exists,
                    Message = exists ? "Movement number already exists." : "Movement number is valid.",
                    SuggestedAlternatives = exists ? await GenerateAlternativeNumbers(trimmedNo) : null
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error validating movement number: {MovementNo}", movementNo);
                return new MovementNoValidationResult
                {
                    IsValid = false,
                    Message = $"Error validating movement number: {ex.Message}"
                };
            }
        }

        public async Task<bool> ExistsAsync(string movementNo)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(movementNo))
                {
                    return false;
                }

                var entity = await _unitOfWork.StockMovements.GetByMovementNoAsync(movementNo.Trim());
                return entity != null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking if stock movement exists with movement number: {MovementNo}", movementNo);
                throw;
            }
        }

        public async Task<MovementNoSearchResult> SearchByMovementNoAsync(string searchTerm, int page = 1, int pageSize = 10)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(searchTerm))
                {
                    return new MovementNoSearchResult
                    {
                        Success = false,
                        Message = "Search term cannot be empty."
                    };
                }

                // الحصول على جميع الحركات
                var allMovements = await _unitOfWork.StockMovements.GetAllAsync();

                // البحث عن الحركات التي تحتوي على مصطلح البحث
                var filteredMovements = allMovements
                    .Where(m => m.MovementNo.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                    .OrderByDescending(m => m.MovementDate)
                    .ThenByDescending(m => m.Id)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                var totalCount = allMovements
                    .Count(m => m.MovementNo.Contains(searchTerm, StringComparison.OrdinalIgnoreCase));

                var result = new MovementNoSearchResult
                {
                    Success = true,
                    Movements = _mapper.Map<List<StockMovementSummaryDto>>(filteredMovements),
                    TotalCount = totalCount,
                    Page = page,
                    PageSize = pageSize,
                    TotalPages = (int)Math.Ceiling((double)totalCount / pageSize)
                };

                _logger.LogDebug("Found {Count} movements matching search term '{SearchTerm}'", totalCount, searchTerm);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching stock movements by movement number: {SearchTerm}", searchTerm);
                return new MovementNoSearchResult
                {
                    Success = false,
                    Message = $"Error searching movements: {ex.Message}"
                };
            }
        }

        public async Task<MovementNoLookupResult> LookupMovementNoAsync(string partialMovementNo)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(partialMovementNo) || partialMovementNo.Length < 2)
                {
                    return new MovementNoLookupResult
                    {
                        Success = false,
                        Message = "Partial movement number must be at least 2 characters."
                    };
                }

                var allMovements = await _unitOfWork.StockMovements.GetAllAsync();

                var matches = allMovements
                    .Where(m => m.MovementNo.StartsWith(partialMovementNo, StringComparison.OrdinalIgnoreCase))
                    .OrderBy(m => m.MovementNo)
                    .Take(20) // الحد الأقصى للنتائج
                    .Select(m => new MovementNoLookupItem
                    {
                        MovementNo = m.MovementNo,
                        MovementDate = m.MovementDate,
                        MovementType = m.MovementType?.Name ?? "غير معروف",
                        IsPosted = m.IsPosted,
                        Id = m.Id
                    })
                    .ToList();

                return new MovementNoLookupResult
                {
                    Success = true,
                    Matches = matches,
                    Count = matches.Count
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error looking up movement numbers: {PartialMovementNo}", partialMovementNo);
                return new MovementNoLookupResult
                {
                    Success = false,
                    Message = $"Error looking up movement numbers: {ex.Message}"
                };
            }
        }

        private async Task CalculateAdditionalStatistics(StockMovementDto dto, warehouse.Domain.Entities.StockMovement entity)
        {
            try
            {
                dto.TotalQuantity = entity.StockMovementLines.Sum(l => l.Quantity);
                dto.TotalCost = entity.StockMovementLines.Sum(l => l.Quantity * (l.UnitCost ?? 0));

                var lineCount = entity.StockMovementLines.Count;
                _logger.LogDebug("Stock movement {MovementNo} has {LineCount} lines", dto.MovementNo, lineCount);

                if (entity.MovementType != null)
                {
                    dto.MovementTypeName = entity.MovementType.Name;
                    dto.MovementTypeDirection = entity.MovementType.Direction;
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Error calculating additional statistics for stock movement {MovementNo}", dto.MovementNo);
            }
        }

        private async Task EnrichWithAdditionalDetails(StockMovementDetailsDto dto, warehouse.Domain.Entities.StockMovement entity)
        {
            try
            {
                // إضافة معلومات المخازن
                if (entity.FromWarehouseId.HasValue)
                {
                    var fromWarehouse = await _unitOfWork.Warehouses.GetByIdAsync(entity.FromWarehouseId.Value);
                    if (fromWarehouse != null)
                    {
                        dto.FromWarehouseDetails = new WarehouseDetails
                        {
                            Id = fromWarehouse.Id,
                            Code = fromWarehouse.Code,
                            Name = fromWarehouse.Name,
                            Location = fromWarehouse.Location,
                            IsActive = fromWarehouse.IsActive
                        };
                    }
                }

                if (entity.ToWarehouseId.HasValue)
                {
                    var toWarehouse = await _unitOfWork.Warehouses.GetByIdAsync(entity.ToWarehouseId.Value);
                    if (toWarehouse != null)
                    {
                        dto.ToWarehouseDetails = new WarehouseDetails
                        {
                            Id = toWarehouse.Id,
                            Code = toWarehouse.Code,
                            Name = toWarehouse.Name,
                            Location = toWarehouse.Location,
                            IsActive = toWarehouse.IsActive
                        };
                    }
                }

                // إضافة معلومات تفصيلية للخطوط
                foreach (var lineDto in dto.Lines)
                {
                    var item = await _unitOfWork.Items.GetByIdAsync(lineDto.ItemId);
                    if (item != null)
                    {
                        lineDto.ItemDetails = new ItemDetails
                        {
                            Code = item.Code,
                            Name = item.Name,
                            Barcode = item.Barcode,
                            CategoryId = item.CategoryId,
                            IsSerialized = item.IsSerialized,
                            IsActive = item.IsActive
                        };

                        if (item.Category != null)
                        {
                            lineDto.ItemDetails.CategoryName = item.Category.Name;
                        }
                    }
                }

                dto.IsPostable = !entity.IsPosted && entity.StockMovementLines.Any();
                dto.IsUnpostable = entity.IsPosted;
                dto.LastModifiedAt = entity.CreatedAt;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Error enriching details for stock movement {MovementNo}", dto.MovementNo);
            }
        }

        private async Task<List<string>> GenerateAlternativeNumbers(string movementNo)
        {
            var alternatives = new List<string>();

            // محاولة إضافة لاحقات مختلفة
            for (int i = 1; i <= 5; i++)
            {
                alternatives.Add($"{movementNo}-{i}");
            }

            // إضافة التاريخ الحالي
            var datePart = DateTime.Now.ToString("yyyyMMdd");
            alternatives.Add($"{movementNo}-{datePart}");

            return alternatives;
        }
    }

    public class MovementNoValidationResult
    {
        public bool IsValid { get; set; }
        public bool Exists { get; set; }
        public string Message { get; set; } = string.Empty;
        public List<string>? SuggestedAlternatives { get; set; }
    }

    public class MovementNoSearchResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public List<StockMovementSummaryDto> Movements { get; set; } = new List<StockMovementSummaryDto>();
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
    }

    public class MovementNoLookupResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public List<MovementNoLookupItem> Matches { get; set; } = new List<MovementNoLookupItem>();
        public int Count { get; set; }
    }

    public class MovementNoLookupItem
    {
        public string MovementNo { get; set; } = null!;
        public DateTime MovementDate { get; set; }
        public string MovementType { get; set; } = null!;
        public bool IsPosted { get; set; }
        public long Id { get; set; }
    }
}
