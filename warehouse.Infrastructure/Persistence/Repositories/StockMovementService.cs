using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using warehouse.Domain.Entities;
using Warehouse.Application.Contracts.StockMovement;
using Warehouse.Application.Interfaces;

namespace warehouse.Infrastructure.Persistence.Repositories
{
    public class StockMovementService : IStockMovementService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<StockMovementService> _logger;

        public StockMovementService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<StockMovementService> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<List<StockMovementDto>> GetAllAsync()
        {
            try
            {
                var entities = await _unitOfWork.StockMovements.GetAllAsync();
                return _mapper.Map<List<StockMovementDto>>(entities);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all stock movements");
                throw;
            }
        }

        public async Task<StockMovementDto?> GetByIdAsync(long id)
        {
            try
            {
                var entity = await _unitOfWork.StockMovements.GetWithDetailsAsync(id);
                if (entity == null) return null;

                return _mapper.Map<StockMovementDto>(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting stock movement by id: {Id}", id);
                throw;
            }
        }

        public async Task<StockMovementDto?> GetByMovementNoAsync(string movementNo)
        {
            try
            {
                var entity = await _unitOfWork.StockMovements.GetByMovementNoAsync(movementNo);
                if (entity == null) return null;

                return _mapper.Map<StockMovementDto>(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting stock movement by movement number: {MovementNo}", movementNo);
                throw;
            }
        }

        public async Task<List<StockMovementDto>> GetByFilterAsync(StockMovementFilter filter)
        {
            try
            {
                var entities = await _unitOfWork.StockMovements.GetByFilterAsync(filter);
                return _mapper.Map<List<StockMovementDto>>(entities);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting stock movements by filter");
                throw;
            }
        }

        public async Task<List<StockMovementDto>> GetByDateRangeAsync(DateTime fromDate, DateTime toDate)
        {
            try
            {
                var entities = await _unitOfWork.StockMovements.GetByDateRangeAsync(fromDate, toDate);
                return _mapper.Map<List<StockMovementDto>>(entities);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting stock movements by date range: {FromDate} to {ToDate}", fromDate, toDate);
                throw;
            }
        }

        public async Task<List<StockMovementDto>> GetByWarehouseAsync(int warehouseId, bool? isPosted = null)
        {
            try
            {
                var entities = await _unitOfWork.StockMovements.GetByWarehouseAsync(warehouseId, isPosted);
                return _mapper.Map<List<StockMovementDto>>(entities);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting stock movements by warehouse: {WarehouseId}", warehouseId);
                throw;
            }
        }

        public async Task<List<StockMovementDto>> GetByItemAsync(int itemId, bool? isPosted = null)
        {
            try
            {
                var entities = await _unitOfWork.StockMovements.GetByItemAsync(itemId, isPosted);
                return _mapper.Map<List<StockMovementDto>>(entities);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting stock movements by item: {ItemId}", itemId);
                throw;
            }
        }

        public async Task<List<StockMovementDto>> GetByMovementTypeAsync(int movementTypeId, bool? isPosted = null)
        {
            try
            {
                var entities = await _unitOfWork.StockMovements.GetByMovementTypeAsync(movementTypeId, isPosted);
                return _mapper.Map<List<StockMovementDto>>(entities);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting stock movements by movement type: {MovementTypeId}", movementTypeId);
                throw;
            }
        }

        public async Task<StockMovementDto> CreateAsync(CreateStockMovementRequest request)
        {
            try
            {
                // 1. التحقق من رقم الحركة
                var exists = await _unitOfWork.StockMovements
                    .MovementNoExistsAsync(request.MovementNo);

                if (exists)
                    throw new InvalidOperationException(
                        $"Stock movement with number '{request.MovementNo}' already exists.");

                // 2. التحقق من نوع الحركة
                var movementType = await _unitOfWork.StockMovementTypes
                    .GetByIdAsync(request.MovementTypeId);

                if (movementType == null)
                    throw new ArgumentException(
                        $"Movement type with id '{request.MovementTypeId}' not found.");

                // 3. التحقق من المخازن
                if (request.FromWarehouseId.HasValue)
                {
                    var fromWarehouse = await _unitOfWork.Warehouses
                        .GetByIdAsync(request.FromWarehouseId.Value);

                    if (fromWarehouse == null)
                        throw new ArgumentException(
                            $"From warehouse with id '{request.FromWarehouseId}' not found.");
                }

                if (request.ToWarehouseId.HasValue)
                {
                    var toWarehouse = await _unitOfWork.Warehouses
                        .GetByIdAsync(request.ToWarehouseId.Value);

                    if (toWarehouse == null)
                        throw new ArgumentException(
                            $"To warehouse with id '{request.ToWarehouseId}' not found.");
                }

                // 4. التحقق من الأصناف والوحدات
                foreach (var line in request.Lines)
                {
                    var item = await _unitOfWork.Items.GetByIdAsync(line.ItemId);
                    if (item == null)
                        throw new ArgumentException($"Item with id '{line.ItemId}' not found.");

                    var unit = await _unitOfWork.Units.GetByIdAsync(line.UnitId);
                    if (unit == null)
                        throw new ArgumentException($"Unit with id '{line.UnitId}' not found.");

                    if (item.UnitId != line.UnitId)
                        throw new InvalidOperationException(
                            $"Unit '{unit.Name}' is not compatible with item '{item.Name}'.");
                }

                // 5. إنشاء الحركة
                var entity = _mapper.Map<StockMovement>(request);
                entity.CreatedAt = request.CreatedAt ?? DateTime.UtcNow;

                foreach (var lineRequest in request.Lines)
                {
                    var line = _mapper.Map<StockMovementLine>(lineRequest);
                    entity.StockMovementLines.Add(line);
                }

                await _unitOfWork.StockMovements.AddAsync(entity);
                await _unitOfWork.SaveChangesAsync();

                // 6. post بعد الحفظ (بدون transaction هنا)
                if (request.IsPosted)
                {
                    await PostMovementAsync(entity.Id);
                }

                // 7. return DTO
                var created = await _unitOfWork.StockMovements
                    .GetWithDetailsAsync(entity.Id);

                return _mapper.Map<StockMovementDto>(created);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating stock movement");
                throw;
            }
        }
        public async Task<StockMovementDto?> UpdateAsync(long id, UpdateStockMovementRequest request)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();

            try
            {
                var entity = await _unitOfWork.StockMovements.GetWithDetailsAsync(id);
                if (entity == null) return null;

                // لا يمكن تعديل حركة مرحلة
                if (entity.IsPosted)
                {
                    throw new InvalidOperationException("Cannot update a posted stock movement.");
                }

                // التحقق من رقم الحركة الجديد
                if (!string.IsNullOrWhiteSpace(request.MovementNo) &&
                    request.MovementNo != entity.MovementNo &&
                    await _unitOfWork.StockMovements.MovementNoExistsAsync(request.MovementNo, id))
                {
                    throw new InvalidOperationException($"Stock movement with number '{request.MovementNo}' already exists.");
                }

                // التحقق من نوع الحركة إذا تم التحديث
                if (request.MovementTypeId.HasValue)
                {
                    var movementType = await _unitOfWork.StockMovementTypes.GetByIdAsync(request.MovementTypeId.Value);
                    if (movementType == null)
                    {
                        throw new ArgumentException($"Movement type with id '{request.MovementTypeId}' not found.");
                    }
                }

                // التحقق من المخازن إذا تم التحديث
                if (request.FromWarehouseId.HasValue && request.FromWarehouseId.Value > 0)
                {
                    var fromWarehouse = await _unitOfWork.Warehouses.GetByIdAsync(request.FromWarehouseId.Value);
                    if (fromWarehouse == null)
                    {
                        throw new ArgumentException($"From warehouse with id '{request.FromWarehouseId}' not found.");
                    }
                }

                if (request.ToWarehouseId.HasValue && request.ToWarehouseId.Value > 0)
                {
                    var toWarehouse = await _unitOfWork.Warehouses.GetByIdAsync(request.ToWarehouseId.Value);
                    if (toWarehouse == null)
                    {
                        throw new ArgumentException($"To warehouse with id '{request.ToWarehouseId}' not found.");
                    }
                }

                // تحديث البيانات الأساسية
                _mapper.Map(request, entity);

                // تحديث الخطوط إذا تم إرسالها
                if (request.Lines != null)
                {
                    // حذف الخطوط القديمة
                  //  _context.StockMovementLines.RemoveRange(entity.StockMovementLines);

                    // إضافة الخطوط الجديدة
                    foreach (var lineRequest in request.Lines)
                    {
                        var item = await _unitOfWork.Items.GetByIdAsync(lineRequest.ItemId);
                        if (item == null)
                        {
                            throw new ArgumentException($"Item with id '{lineRequest.ItemId}' not found.");
                        }

                        var unit = await _unitOfWork.Units.GetByIdAsync(lineRequest.UnitId);
                        if (unit == null)
                        {
                            throw new ArgumentException($"Unit with id '{lineRequest.UnitId}' not found.");
                        }

                        if (item.UnitId != lineRequest.UnitId)
                        {
                            throw new InvalidOperationException($"Unit '{unit.Name}' is not compatible with item '{item.Name}'.");
                        }

                        var line = _mapper.Map<StockMovementLine>(lineRequest);
                        line.StockMovementId = id;
                        entity.StockMovementLines.Add(line);
                    }
                }

                _unitOfWork.StockMovements.Update(entity);
                await _unitOfWork.SaveChangesAsync();

                // إذا طلب الترحيل بعد التحديث
                if (request.IsPosted.HasValue && request.IsPosted.Value && !entity.IsPosted)
                {
                    await PostMovementAsync(id);
                }

                await transaction.CommitAsync();

                var updatedMovement = await _unitOfWork.StockMovements.GetWithDetailsAsync(id);
                return _mapper.Map<StockMovementDto>(updatedMovement);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Error updating stock movement: {Id}", id);
                throw;
            }
        }

        public async Task<bool> DeleteAsync(long id)
        {
            try
            {
                var entity = await _unitOfWork.StockMovements.GetByIdAsync((int) id);
                if (entity == null) return false;

                // لا يمكن حذف حركة مرحلة
                if (entity.IsPosted)
                {
                    throw new InvalidOperationException("Cannot delete a posted stock movement.");
                }

                _unitOfWork.StockMovements.Delete(entity);
                await _unitOfWork.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting stock movement: {Id}", id);
                throw;
            }
        }

        public async Task<bool> PostMovementAsync(long id)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();

            try
            {
                var entity = await _unitOfWork.StockMovements.GetWithDetailsAsync(id);
                if (entity == null) return false;

                // التحقق من أن الحركة ليست مرحلة بالفعل
                if (entity.IsPosted)
                {
                    throw new InvalidOperationException("Stock movement is already posted.");
                }

                // التحقق من وجود خطوط
                if (!entity.StockMovementLines.Any())
                {
                    throw new InvalidOperationException("Cannot post stock movement with no lines.");
                }

                // الحصول على نوع الحركة
                var movementType = await _unitOfWork.StockMovementTypes.GetByIdAsync(entity.MovementTypeId);
                if (movementType == null)
                {
                    throw new InvalidOperationException("Movement type not found.");
                }

                // التحقق من صحة المخازن بناءً على نوع الحركة
                ValidateWarehousesForMovementType(movementType.Direction, entity.FromWarehouseId, entity.ToWarehouseId);

                // تنفيذ الحركة على المخزون (هنا يمكن إضافة منطق تحديث المخزون)
                await ProcessStockMovementAsync(entity, movementType.Direction);

                // تحديث حالة الترحيل
                entity.IsPosted = true;
                _unitOfWork.StockMovements.Update(entity);
                await _unitOfWork.SaveChangesAsync();

                await transaction.CommitAsync();
                return true;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Error posting stock movement: {Id}", id);
                throw;
            }
        }

        public async Task<bool> UnpostMovementAsync(long id)
        {
            using var transaction = await _unitOfWork.BeginTransactionAsync();

            try
            {
                var entity = await _unitOfWork.StockMovements.GetWithDetailsAsync(id);
                if (entity == null) return false;

                if (!entity.IsPosted)
                {
                    throw new InvalidOperationException("Stock movement is not posted.");
                }

                // الحصول على نوع الحركة
                var movementType = await _unitOfWork.StockMovementTypes.GetByIdAsync(entity.MovementTypeId);
                if (movementType == null)
                {
                    throw new InvalidOperationException("Movement type not found.");
                }

                // التراجع عن تأثير الحركة على المخزون
                await ReverseStockMovementAsync(entity, movementType.Direction);

                // تحديث حالة الترحيل
                entity.IsPosted = false;
                _unitOfWork.StockMovements.Update(entity);
                await _unitOfWork.SaveChangesAsync();

                await transaction.CommitAsync();
                return true;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Error unposting stock movement: {Id}", id);
                throw;
            }
        }

        private void ValidateWarehousesForMovementType(byte direction, int? fromWarehouseId, int? toWarehouseId)
        {
            switch (direction)
            {
                case 1: // دخول
                    if (!toWarehouseId.HasValue)
                        throw new InvalidOperationException("To warehouse is required for IN movement.");
                    break;
                case 2: // خروج
                    if (!fromWarehouseId.HasValue)
                        throw new InvalidOperationException("From warehouse is required for OUT movement.");
                    break;
                case 3: // تحويل بين مخازن
                    if (!fromWarehouseId.HasValue || !toWarehouseId.HasValue)
                        throw new InvalidOperationException("Both from and to warehouses are required for TRANSFER movement.");
                    if (fromWarehouseId.Value == toWarehouseId.Value)
                        throw new InvalidOperationException("From and to warehouses cannot be the same for TRANSFER movement.");
                    break;
                case 4: // تعديل
                    if (!fromWarehouseId.HasValue)
                        throw new InvalidOperationException("Warehouse is required for ADJUSTMENT movement.");
                    break;
            }
        }

        private async Task ProcessStockMovementAsync(StockMovement movement, byte direction)
        {
            // هنا يتم تنفيذ المنطق الخاص بتحديث المخزون
            // هذا مجرد مثال، يجب تعديله ليناسب منطق عملك
            switch (direction)
            {
                case 1: // دخول
                    // زيادة المخزون في المستودع الهدف
                    await UpdateStockQuantityAsync(movement.ToWarehouseId.Value, movement.StockMovementLines, true);
                    break;
                case 2: // خروج
                    // تقليل المخزون من المستودع المصدر
                    await UpdateStockQuantityAsync(movement.FromWarehouseId.Value, movement.StockMovementLines, false);
                    break;
                case 3: // تحويل بين مخازن
                    // تقليل من المصدر وزيادة في الهدف
                    await UpdateStockQuantityAsync(movement.FromWarehouseId.Value, movement.StockMovementLines, false);
                    await UpdateStockQuantityAsync(movement.ToWarehouseId.Value, movement.StockMovementLines, true);
                    break;
                case 4: // تعديل
                    // تحديث المخزون بالقيمة الجديدة
                    await AdjustStockQuantityAsync(movement.FromWarehouseId.Value, movement.StockMovementLines);
                    break;
            }
        }

        private async Task ReverseStockMovementAsync(StockMovement movement, byte direction)
        {
            // التراجع عن التغييرات
            switch (direction)
            {
                case 1: // دخول
                    await UpdateStockQuantityAsync(movement.ToWarehouseId.Value, movement.StockMovementLines, false);
                    break;
                case 2: // خروج
                    await UpdateStockQuantityAsync(movement.FromWarehouseId.Value, movement.StockMovementLines, true);
                    break;
                case 3: // تحويل بين مخازن
                    await UpdateStockQuantityAsync(movement.ToWarehouseId.Value, movement.StockMovementLines, false);
                    await UpdateStockQuantityAsync(movement.FromWarehouseId.Value, movement.StockMovementLines, true);
                    break;
                case 4: // تعديل
                    // التراجع عن التعديل (يعتمد على منطق التعديل)
                    await ReverseAdjustmentAsync(movement.FromWarehouseId.Value, movement.StockMovementLines);
                    break;
            }
        }

        private async Task UpdateStockQuantityAsync(int warehouseId, ICollection<StockMovementLine> lines, bool isIncrease)
        {
            // هنا يجب تنفيذ منطق تحديث المخزون
            // هذه مجرد طريقة تجميلية، تحتاج إلى تعديل
            foreach (var line in lines)
            {
                // البحث عن سجل المخزون الحالي وتحديثه
                // await _stockService.UpdateStockAsync(warehouseId, line.ItemId, line.Quantity, isIncrease);
                _logger.LogInformation($"Updating stock for item {line.ItemId} in warehouse {warehouseId}: {(isIncrease ? "Increase" : "Decrease")} by {line.Quantity}");
            }
            await Task.CompletedTask;
        }

        private async Task AdjustStockQuantityAsync(int warehouseId, ICollection<StockMovementLine> lines)
        {
            foreach (var line in lines)
            {
                // تعيين المخزون إلى قيمة محددة
                // await _stockService.SetStockAsync(warehouseId, line.ItemId, line.Quantity);
                _logger.LogInformation($"Adjusting stock for item {line.ItemId} in warehouse {warehouseId} to {line.Quantity}");
            }
            await Task.CompletedTask;
        }

        private async Task ReverseAdjustmentAsync(int warehouseId, ICollection<StockMovementLine> lines)
        {
            // التراجع عن التعديل (يعتمد على كيفية حفظ القيمة السابقة)
            _logger.LogInformation($"Reversing adjustment for warehouse {warehouseId}");
            await Task.CompletedTask;
        }

        public async Task<bool> MovementNoExistsAsync(string movementNo, long? excludeId = null)
        {
            return await _unitOfWork.StockMovements.MovementNoExistsAsync(movementNo, excludeId);
        }

        public async Task<int> GetMovementCountAsync(DateTime? fromDate = null, DateTime? toDate = null)
        {
            return await _unitOfWork.StockMovements.GetMovementCountAsync(fromDate, toDate);
        }

        public async Task<decimal> GetTotalQuantityAsync(int? itemId = null, int? warehouseId = null, DateTime? fromDate = null, DateTime? toDate = null)
        {
            return await _unitOfWork.StockMovements.GetTotalQuantityAsync(itemId, warehouseId, fromDate, toDate);
        }

        public async Task<bool> IsMovementPostedAsync(long id)
        {
            return await _unitOfWork.StockMovements.IsMovementPostedAsync(id);
        }
    }

}

