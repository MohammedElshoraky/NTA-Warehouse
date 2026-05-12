using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.StockMovement;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.StockMovement
{
    public class GetStockMovementByIdUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<GetStockMovementByIdUseCase> _logger;

        public GetStockMovementByIdUseCase(IUnitOfWork unitOfWork, IMapper mapper, ILogger<GetStockMovementByIdUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<StockMovementDto?> ExecuteAsync(long id)
        {
            try
            {
                _logger.LogDebug("Fetching stock movement with id: {Id}", id);

                // جلب الحركة مع جميع التفاصيل
                var entity = await _unitOfWork.StockMovements.GetWithDetailsAsync(id);

                if (entity == null)
                {
                    _logger.LogWarning("Stock movement with id {Id} not found", id);
                    return null;
                }

                _logger.LogDebug("Successfully retrieved stock movement {MovementNo} with id {Id}", entity.MovementNo, id);

                // تحويل إلى DTO
                var dto = _mapper.Map<StockMovementDto>(entity);

                // حساب الإحصائيات الإضافية
                await CalculateAdditionalStatistics(dto, entity);

                return dto;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting stock movement by id: {Id}", id);
                throw;
            }
        }

        private async Task CalculateAdditionalStatistics(StockMovementDto dto, warehouse.Domain.Entities.StockMovement entity)
        {
            try
            {
                // إضافة معلومات إضافية قد تكون مفيدة
                dto.TotalQuantity = entity.StockMovementLines.Sum(l => l.Quantity);
                dto.TotalCost = entity.StockMovementLines.Sum(l => l.Quantity * (l.UnitCost ?? 0));

                // إذا كان هناك معلومات إضافية عن المستخدم الذي أنشأ الحركة
                // يمكن إضافتها هنا

                // إضافة عدد الخطوط
                var lineCount = entity.StockMovementLines.Count;
                _logger.LogDebug("Stock movement {MovementNo} has {LineCount} lines", dto.MovementNo, lineCount);

                // إضافة معلومات عن نوع الحركة
                if (entity.MovementType != null)
                {
                    dto.MovementTypeName = entity.MovementType.Name;
                    dto.MovementTypeDirection = entity.MovementType.Direction;
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Error calculating additional statistics for stock movement {Id}", dto.Id);
                // لا نريد أن يفشل الاستعلام بسبب أخطاء في الإحصائيات
            }
        }

        public async Task<StockMovementDetailsDto?> ExecuteWithDetailsAsync(long id)
        {
            try
            {
                _logger.LogDebug("Fetching stock movement with full details for id: {Id}", id);

                var entity = await _unitOfWork.StockMovements.GetWithDetailsAsync(id);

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
                _logger.LogError(ex, "Error getting stock movement with details by id: {Id}", id);
                throw;
            }
        }

        private async Task EnrichWithAdditionalDetails(StockMovementDetailsDto dto, warehouse.Domain.Entities.StockMovement entity)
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

                    // إضافة معلومات الفئة
                    if (item.Category != null)
                    {
                        lineDto.ItemDetails.CategoryName = item.Category.Name;
                    }
                }
            }

            // إضافة معلومات عن حالة الترحيل
            dto.IsPostable = !entity.IsPosted && entity.StockMovementLines.Any();
            dto.IsUnpostable = entity.IsPosted;

            // إضافة تاريخ التعديلات (إذا كان موجوداً في الكيان)
            dto.LastModifiedAt = entity.CreatedAt; // يمكن تعديله إذا كان هناك تاريخ تعديل
        }

        public async Task<StockMovementSummaryDto?> GetSummaryAsync(long id)
        {
            try
            {
                var entity = await _unitOfWork.StockMovements.GetWithDetailsAsync(id);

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

                return summary;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting stock movement summary by id: {Id}", id);
                throw;
            }
        }

        public async Task<bool> ExistsAsync(long id)
        {
            try
            {
                var entity = await _unitOfWork.StockMovements.GetByIdAsync((int)id);
                return entity != null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking if stock movement exists with id: {Id}", id);
                throw;
            }
        }

        public async Task<bool> IsPostedAsync(long id)
        {
            try
            {
                return await _unitOfWork.StockMovements.IsMovementPostedAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking if stock movement is posted with id: {Id}", id);
                throw;
            }
        }
    }
}
