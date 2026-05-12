using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.Contracts.StockMovement
{
    public class GetAllStockMovementsUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<GetAllStockMovementsUseCase> _logger;

        public GetAllStockMovementsUseCase(IUnitOfWork unitOfWork, IMapper mapper, ILogger<GetAllStockMovementsUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<List<StockMovementDto>> ExecuteAsync(int StateCode =0)
        {
            try
            {
                _logger.LogDebug("Fetching all stock movements");

                var entities = await _unitOfWork.StockMovements.GetAllAsync();
                if (StateCode!=0)
                {
                    entities = entities.Where(a => a.MovementTypeId == StateCode);
                }
               

                _logger.LogDebug("Retrieved {Count} stock movements", entities.Count());

                var dtos = _mapper.Map<List<StockMovementDto>>(entities);

                // حساب الإحصائيات لكل حركة
                foreach (var dto in dtos)
                {
                    var entity = entities.FirstOrDefault(e => e.Id == dto.Id);
                    if (entity != null)
                    {
                        dto.TotalQuantity = entity.StockMovementLines.Sum(l => l.Quantity);
                        dto.TotalCost = entity.StockMovementLines.Sum(l => l.Quantity * (l.UnitCost ?? 0));
                    }
                }

                _logger.LogInformation("Successfully retrieved all stock movements");
                return dtos;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all stock movements");
                throw;
            }
        }

        public async Task<StockMovementsResult> ExecutePagedAsync(int page = 1, int pageSize = 20, string? sortBy = null, bool ascending = true)
        {
            try
            {
                _logger.LogDebug("Fetching stock movements - Page: {Page}, PageSize: {PageSize}, SortBy: {SortBy}, Ascending: {Ascending}",
                    page, pageSize, sortBy, ascending);

                if (page < 1) page = 1;
                if (pageSize < 1) pageSize = 20;
                if (pageSize > 100) pageSize = 100; // حد أقصى للحماية

                var allEntities = await _unitOfWork.StockMovements.GetAllAsync();

                // التصفية والترتيب
                var query = allEntities.AsQueryable();

                // التطبيق
                if (!string.IsNullOrWhiteSpace(sortBy))
                {
                    query = ApplySorting(query, sortBy, ascending);
                }
                else
                {
                    // الترتيب الافتراضي
                    query = query.OrderByDescending(m => m.MovementDate)
                                .ThenByDescending(m => m.Id);
                }

                var totalCount = query.Count();
                var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

                // التقسيم إلى صفحات
                var pagedEntities = query
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                var dtos = _mapper.Map<List<StockMovementSummaryDto>>(pagedEntities);

                // حساب الإحصائيات
                var statistics = await CalculateStatisticsAsync(allEntities);

                var result = new StockMovementsResult
                {
                    Success = true,
                    Movements = dtos,
                    Page = page,
                    PageSize = pageSize,
                    TotalCount = totalCount,
                    TotalPages = totalPages,
                    HasPreviousPage = page > 1,
                    HasNextPage = page < totalPages,
                    Statistics = statistics
                };

                _logger.LogDebug("Retrieved {Count} stock movements for page {Page}", dtos.Count, page);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting paged stock movements");
                return new StockMovementsResult
                {
                    Success = false,
                    Message = $"Error: {ex.Message}"
                };
            }
        }

        public async Task<StockMovementsResult> ExecuteFilteredAsync(StockMovementFilter filter, int page = 1, int pageSize = 20)
        {
            try
            {
                _logger.LogDebug("Fetching stock movements with filter - Page: {Page}, PageSize: {PageSize}", page, pageSize);

                if (page < 1) page = 1;
                if (pageSize < 1) pageSize = 20;
                if (pageSize > 100) pageSize = 100;

                var filteredEntities = await _unitOfWork.StockMovements.GetByFilterAsync(filter);

                var totalCount = filteredEntities.Count();
                var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

                // التقسيم إلى صفحات
                var pagedEntities = filteredEntities
                    .OrderByDescending(m => m.MovementDate)
                    .ThenByDescending(m => m.Id)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                var dtos = _mapper.Map<List<StockMovementSummaryDto>>(pagedEntities);

                // حساب الإحصائيات للنتائج المصفاة
                var statistics = await CalculateStatisticsAsync(filteredEntities);

                var result = new StockMovementsResult
                {
                    Success = true,
                    Movements = dtos,
                    Page = page,
                    PageSize = pageSize,
                    TotalCount = totalCount,
                    TotalPages = totalPages,
                    HasPreviousPage = page > 1,
                    HasNextPage = page < totalPages,
                    Statistics = statistics,
                    FilterApplied = true,
                    Filter = filter
                };

                _logger.LogDebug("Retrieved {Count} filtered stock movements", dtos.Count);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting filtered stock movements");
                return new StockMovementsResult
                {
                    Success = false,
                    Message = $"Error: {ex.Message}"
                };
            }
        }

        public async Task<StockMovementsResult> ExecuteByDateRangeAsync(DateTime fromDate, DateTime toDate, int page = 1, int pageSize = 20)
        {
            try
            {
                _logger.LogDebug("Fetching stock movements by date range {FromDate} to {ToDate}", fromDate, toDate);

                if (fromDate > toDate)
                {
                    throw new ArgumentException("From date cannot be after to date.");
                }

                var entities = await _unitOfWork.StockMovements.GetByDateRangeAsync(fromDate, toDate);

                var totalCount = entities.Count();
                var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

                // التقسيم إلى صفحات
                var pagedEntities = entities
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                var dtos = _mapper.Map<List<StockMovementSummaryDto>>(pagedEntities);

                // حساب إحصائيات خاصة بالنطاق الزمني
                var statistics = new StockMovementStatistics
                {
                    TotalMovements = totalCount,
                    PostedMovements = entities.Count(e => e.IsPosted),
                    DraftMovements = entities.Count(e => !e.IsPosted),
                    TotalQuantity = entities.SumMany(e => e.StockMovementLines.Sum(l => l.Quantity)),
                    TotalCost = entities.SumMany(e => e.StockMovementLines.Sum(l => l.Quantity * (l.UnitCost ?? 0))),
                    AverageLinesPerMovement = entities.Any() ?
                        entities.Average(e => e.StockMovementLines.Count) : 0,
                    DateRange = new DateRange { FromDate = fromDate, ToDate = toDate }
                };

                var result = new StockMovementsResult
                {
                    Success = true,
                    Movements = dtos,
                    Page = page,
                    PageSize = pageSize,
                    TotalCount = totalCount,
                    TotalPages = totalPages,
                    HasPreviousPage = page > 1,
                    HasNextPage = page < totalPages,
                    Statistics = statistics,
                    DateRangeApplied = true
                };

                _logger.LogDebug("Retrieved {Count} stock movements in date range", dtos.Count);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting stock movements by date range");
                return new StockMovementsResult
                {
                    Success = false,
                    Message = $"Error: {ex.Message}"
                };
            }
        }

        public async Task<StockMovementStatistics> GetStatisticsAsync()
        {
            try
            {
                _logger.LogDebug("Calculating stock movement statistics");

                var allEntities = await _unitOfWork.StockMovements.GetAllAsync();
                return await CalculateStatisticsAsync(allEntities);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calculating stock movement statistics");
                throw;
            }
        }

        public async Task<Dictionary<int, int>> GetMovementsCountByTypeAsync()
        {
            try
            {
                var allEntities = await _unitOfWork.StockMovements.GetAllAsync();

                return allEntities
                    .GroupBy(m => m.MovementTypeId)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Count()
                    );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting movements count by type");
                throw;
            }
        }

        public async Task<Dictionary<int, int>> GetMovementsCountByWarehouseAsync()
        {
            try
            {
                var allEntities = await _unitOfWork.StockMovements.GetAllAsync();

                var result = new Dictionary<int, int>();

                foreach (var movement in allEntities)
                {
                    if (movement.FromWarehouseId.HasValue)
                    {
                        var warehouseId = movement.FromWarehouseId.Value;
                        result[warehouseId] = result.GetValueOrDefault(warehouseId) + 1;
                    }

                    if (movement.ToWarehouseId.HasValue)
                    {
                        var warehouseId = movement.ToWarehouseId.Value;
                        result[warehouseId] = result.GetValueOrDefault(warehouseId) + 1;
                    }
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting movements count by warehouse");
                throw;
            }
        }

        public async Task<List<RecentMovementDto>> GetRecentMovementsAsync(int count = 10)
        {
            try
            {
                _logger.LogDebug("Fetching {Count} recent stock movements", count);

                var allEntities = await _unitOfWork.StockMovements.GetAllAsync();

                var recentMovements = allEntities
                    .OrderByDescending(m => m.MovementDate)
                    .ThenByDescending(m => m.Id)
                    .Take(count)
                    .ToList();

                var dtos = _mapper.Map<List<RecentMovementDto>>(recentMovements);

                _logger.LogDebug("Retrieved {Count} recent stock movements", dtos.Count);
                return dtos;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting recent stock movements");
                throw;
            }
        }

        public async Task<List<StockMovementDto>> GetMovementsForExportAsync(StockMovementFilter? filter = null)
        {
            try
            {
                _logger.LogDebug("Preparing stock movements for export");

                IEnumerable<warehouse.Domain.Entities.StockMovement> entities;

                if (filter != null)
                {
                    entities = await _unitOfWork.StockMovements.GetByFilterAsync(filter);
                }
                else
                {
                    entities = await _unitOfWork.StockMovements.GetAllAsync();
                }

                var dtos = _mapper.Map<List<StockMovementDto>>(entities);

                // إضافة جميع البيانات اللازمة للتصدير
                foreach (var dto in dtos)
                {
                    var entity = entities.FirstOrDefault(e => e.Id == dto.Id);
                    if (entity != null)
                    {
                        dto.TotalQuantity = entity.StockMovementLines.Sum(l => l.Quantity);
                        dto.TotalCost = entity.StockMovementLines.Sum(l => l.Quantity * (l.UnitCost ?? 0));

                        // إضافة أسماء المخازن إذا لم تكن موجودة
                        if (string.IsNullOrEmpty(dto.FromWarehouseName) && entity.FromWarehouse != null)
                        {
                            dto.FromWarehouseName = entity.FromWarehouse.Name;
                        }

                        if (string.IsNullOrEmpty(dto.ToWarehouseName) && entity.ToWarehouse != null)
                        {
                            dto.ToWarehouseName = entity.ToWarehouse.Name;
                        }
                    }
                }

                _logger.LogDebug("Prepared {Count} stock movements for export", dtos.Count);
                return dtos;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error preparing stock movements for export");
                throw;
            }
        }

        private IQueryable<warehouse.Domain.Entities.StockMovement> ApplySorting(IQueryable<warehouse.Domain.Entities.StockMovement> query, string sortBy, bool ascending)
        {
            return sortBy.ToLower() switch
            {
                "movementno" => ascending ?
                    query.OrderBy(m => m.MovementNo) :
                    query.OrderByDescending(m => m.MovementNo),
                "movementdate" => ascending ?
                    query.OrderBy(m => m.MovementDate) :
                    query.OrderByDescending(m => m.MovementDate),
                "referenceno" => ascending ?
                    query.OrderBy(m => m.ReferenceNo) :
                    query.OrderByDescending(m => m.ReferenceNo),
                "isposted" => ascending ?
                    query.OrderBy(m => m.IsPosted) :
                    query.OrderByDescending(m => m.IsPosted),
                "createdat" => ascending ?
                    query.OrderBy(m => m.CreatedAt) :
                    query.OrderByDescending(m => m.CreatedAt),
                _ => query.OrderByDescending(m => m.MovementDate)
                         .ThenByDescending(m => m.Id)
            };
        }

        private async Task<StockMovementStatistics> CalculateStatisticsAsync(IEnumerable<warehouse.Domain.Entities.StockMovement> entities)
        {
            var statistics = new StockMovementStatistics
            {
                TotalMovements = entities.Count(),
                PostedMovements = entities.Count(e => e.IsPosted),
                DraftMovements = entities.Count(e => !e.IsPosted),
                TotalQuantity = entities.SumMany(e => e.StockMovementLines.Sum(l => l.Quantity)),
                TotalCost = entities.SumMany(e => e.StockMovementLines.Sum(l => l.Quantity * (l.UnitCost ?? 0))),
                AverageLinesPerMovement = entities.Any() ?
                    entities.Average(e => e.StockMovementLines.Count) : 0,
                EarliestMovementDate = entities.Any() ?
                    entities.Min(e => e.MovementDate) : (DateTime?)null,
                LatestMovementDate = entities.Any() ?
                    entities.Max(e => e.MovementDate) : (DateTime?)null
            };

            // حساب الإحصائيات حسب نوع الحركة
            var movementTypes = await _unitOfWork.StockMovementTypes.GetAllAsync();
            foreach (var movementType in movementTypes)
            {
                var count = entities.Count(e => e.MovementTypeId == movementType.Id);
                if (count > 0)
                {
                    statistics.MovementsByType.Add(new MovementTypeStatistic
                    {
                        MovementTypeId = movementType.Id,
                        MovementTypeName = movementType.Name,
                        Count = count
                    });
                }
            }

            return statistics;
        }
    }

    public class StockMovementsResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public List<StockMovementSummaryDto> Movements { get; set; } = new List<StockMovementSummaryDto>();
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public int TotalPages { get; set; }
        public bool HasPreviousPage { get; set; }
        public bool HasNextPage { get; set; }
        public StockMovementStatistics? Statistics { get; set; }
        public bool FilterApplied { get; set; }
        public StockMovementFilter? Filter { get; set; }
        public bool DateRangeApplied { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }

    public class StockMovementStatistics
    {
        public int TotalMovements { get; set; }
        public int PostedMovements { get; set; }
        public int DraftMovements { get; set; }
        public decimal TotalQuantity { get; set; }
        public decimal TotalCost { get; set; }
        public double AverageLinesPerMovement { get; set; }
        public DateTime? EarliestMovementDate { get; set; }
        public DateTime? LatestMovementDate { get; set; }
        public List<MovementTypeStatistic> MovementsByType { get; set; } = new List<MovementTypeStatistic>();
        public DateRange? DateRange { get; set; }
    }

    public class MovementTypeStatistic
    {
        public int MovementTypeId { get; set; }
        public string MovementTypeName { get; set; } = null!;
        public int Count { get; set; }
    }

    public class RecentMovementDto
    {
        public long Id { get; set; }
        public string MovementNo { get; set; } = null!;
        public string MovementTypeName { get; set; } = null!;
        public DateTime MovementDate { get; set; }
        public string? FromWarehouseName { get; set; }
        public string? ToWarehouseName { get; set; }
        public bool IsPosted { get; set; }
        public int LinesCount { get; set; }
        public decimal TotalQuantity { get; set; }
        public TimeSpan TimeAgo { get; set; }
    }

    public class DateRange
    {
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
    }

    public static class EnumerableExtensions
    {
        public static decimal SumMany<TSource>(this IEnumerable<TSource> source, Func<TSource, decimal> selector)
        {
            return source.Aggregate(0m, (sum, item) => sum + selector(item));
        }
    }
}
