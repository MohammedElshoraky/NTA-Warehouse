using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.StockMovement;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.StockMovement
{
    public class UpdateStockMovementUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<UpdateStockMovementUseCase> _logger;

        public UpdateStockMovementUseCase(IUnitOfWork unitOfWork, IMapper mapper, ILogger<UpdateStockMovementUseCase> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<StockMovementDto?> ExecuteAsync(long id, UpdateStockMovementRequest request)
        {
            try
            {
                // التحقق من وجود الحركة
                var existingMovement = await _unitOfWork.StockMovements.GetByIdAsync((int)id);
                if (existingMovement == null)
                {
                    _logger.LogWarning("Stock movement with id {Id} not found", id);
                    return null;
                }

                // لا يمكن تعديل حركة مرحلة
                if (existingMovement.IsPosted)
                {
                    throw new InvalidOperationException("Cannot update a posted stock movement.");
                }

                // التحقق من رقم الحركة إذا تم التحديث
                if (!string.IsNullOrWhiteSpace(request.MovementNo) &&
                    request.MovementNo != existingMovement.MovementNo)
                {
                    if (await _unitOfWork.StockMovements.MovementNoExistsAsync(request.MovementNo, id))
                    {
                        throw new InvalidOperationException($"Stock movement with number '{request.MovementNo}' already exists.");
                    }
                }

                // التحقق من نوع الحركة إذا تم التحديث
                if (request.MovementTypeId.HasValue)
                {
                    var movementType = await _unitOfWork.StockMovementTypes.GetByIdAsync(request.MovementTypeId.Value);
                    if (movementType == null)
                    {
                        throw new ArgumentException($"Movement type with id {request.MovementTypeId} not found.");
                    }
                }

                // التحقق من المخازن إذا تم التحديث
                if (request.FromWarehouseId.HasValue)
                {
                    if (request.FromWarehouseId.Value > 0)
                    {
                        var fromWarehouse = await _unitOfWork.Warehouses.GetByIdAsync(request.FromWarehouseId.Value);
                        if (fromWarehouse == null)
                        {
                            throw new ArgumentException($"From warehouse with id {request.FromWarehouseId} not found.");
                        }
                    }
                }

                if (request.ToWarehouseId.HasValue)
                {
                    if (request.ToWarehouseId.Value > 0)
                    {
                        var toWarehouse = await _unitOfWork.Warehouses.GetByIdAsync(request.ToWarehouseId.Value);
                        if (toWarehouse == null)
                        {
                            throw new ArgumentException($"To warehouse with id {request.ToWarehouseId} not found.");
                        }
                    }
                }

                // التحقق من الخطوط إذا تم إرسالها
                if (request.Lines != null && request.Lines.Count > 0)
                {
                    foreach (var line in request.Lines)
                    {
                        var item = await _unitOfWork.Items.GetByIdAsync(line.ItemId);
                        if (item == null)
                        {
                            throw new ArgumentException($"Item with id {line.ItemId} not found.");
                        }

                        var unit = await _unitOfWork.Units.GetByIdAsync(line.UnitId);
                        if (unit == null)
                        {
                            throw new ArgumentException($"Unit with id {line.UnitId} not found.");
                        }

                        // التحقق من توافق الوحدة مع الصنف
                        if (item.UnitId != line.UnitId)
                        {
                            throw new InvalidOperationException($"Unit '{unit.Name}' is not compatible with item '{item.Name}'.");
                        }

                        // التحقق من أن الكمية صحيحة
                        if (line.Quantity <= 0)
                        {
                            throw new ArgumentException($"Quantity must be greater than 0 for item {item.Name}.");
                        }
                    }
                }

                // تطبيق التحديثات
                if (!string.IsNullOrWhiteSpace(request.MovementNo))
                {
                    existingMovement.MovementNo = request.MovementNo;
                }

                if (request.MovementTypeId.HasValue)
                {
                    existingMovement.MovementTypeId = request.MovementTypeId.Value;
                }

                if (request.FromWarehouseId.HasValue)
                {
                    existingMovement.FromWarehouseId = request.FromWarehouseId.Value == 0 ? null : request.FromWarehouseId.Value;
                }

                if (request.ToWarehouseId.HasValue)
                {
                    existingMovement.ToWarehouseId = request.ToWarehouseId.Value == 0 ? null : request.ToWarehouseId.Value;
                }

                if (request.MovementDate.HasValue)
                {
                    existingMovement.MovementDate = request.MovementDate.Value;
                }

                if (!string.IsNullOrWhiteSpace(request.ReferenceNo))
                {
                    existingMovement.ReferenceNo = request.ReferenceNo;
                }

                if (!string.IsNullOrWhiteSpace(request.Notes))
                {
                    existingMovement.Notes = request.Notes;
                }

                if (request.IsPosted.HasValue)
                {
                    existingMovement.IsPosted = request.IsPosted.Value;
                }

                // تحديث الخطوط إذا تم إرسالها
                if (request.Lines != null)
                {
                    // حذف الخطوط القديمة
                    //_unitOfWork.StockMovementLines.DeleteRange(existingMovement.StockMovementLines);

                    // إضافة الخطوط الجديدة
                    foreach (var lineRequest in request.Lines)
                    {
                        var newLine = _mapper.Map< warehouse.Domain.Entities.StockMovementLine>(lineRequest);
                        newLine.StockMovementId = id;
                        existingMovement.StockMovementLines.Add(newLine);
                    }
                }

                // حفظ التغييرات
                _unitOfWork.StockMovements.Update(existingMovement);
                await _unitOfWork.SaveChangesAsync();

                // إذا طلب الترحيل وكانت الحركة لم تكن مرحلة
                if (request.IsPosted.HasValue && request.IsPosted.Value && !existingMovement.IsPosted)
                {
                    //var postUseCase = new PostStockMovementUseCase(_unitOfWork, _logger);
                    //await postUseCase.ExecuteAsync(id);
                }

                // جلب البيانات المحدثة
                var updatedMovement = await _unitOfWork.StockMovements.GetWithDetailsAsync(id);
                return _mapper.Map<StockMovementDto>(updatedMovement);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating stock movement with id: {Id}", id);
                throw;
            }
        }
    }
}
