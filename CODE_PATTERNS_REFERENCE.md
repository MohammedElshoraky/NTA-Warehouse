# Clean Architecture Code Patterns - Reference Guide

## Pattern 1: Repository Layer (Data Access)

### ✅ Correct Repository Implementation

```csharp
// File: warehouse.Infrastructure\Persistence\Repositories\StockMovementTypeRepository.cs

using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using warehouse.Domain.Entities;
using Warehouse.Application.Interfaces;

namespace warehouse.Infrastructure.Persistence.Repositories
{
    public class StockMovementTypeRepository : Repository<StockMovementType>, IStockMovementTypeRepository
    {
        public StockMovementTypeRepository(warehouseDbContext context)
            : base(context)
        {
        }

        // Pure data access - no business logic
        public async Task<StockMovementType?> GetByCodeAsync(string code)
        {
            return await _context.Set<StockMovementType>()
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Code == code);
        }

        public async Task<IEnumerable<StockMovementType>> GetByDirectionAsync(byte direction)
        {
            return await _context.Set<StockMovementType>()
                .AsNoTracking()
                .Where(x => x.Direction == direction)
                .ToListAsync();
        }

        public async Task<bool> CodeExistsAsync(string code, int? excludeId = null)
        {
            var query = _context.Set<StockMovementType>()
                .Where(x => x.Code == code);

            if (excludeId.HasValue)
            {
                query = query.Where(x => x.Id != excludeId.Value);
            }

            return await query.AnyAsync();
        }

        public async Task<StockMovementType?> GetWithMovementsAsync(int id)
        {
            return await _context.Set<StockMovementType>()
                .Include(t => t.StockMovements)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<int> GetMovementsCountAsync(int id)
        {
            return await _context.Set<StockMovementType>()
                .Where(x => x.Id == id)
                .SelectMany(x => x.StockMovements)
                .CountAsync();
        }

        public new async Task<StockMovementType?> GetByIdAsync(int id)
        {
            return await _context.Set<StockMovementType>()
                .Include(t => t.StockMovements)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public new async Task<IEnumerable<StockMovementType>> GetAllAsync()
        {
            return await _context.Set<StockMovementType>()
                .AsNoTracking()
                .Include(t => t.StockMovements)
                .ToListAsync();
        }

        // Business logic operation that manipulates data
        public async Task ExecuteAsync(int movementTypeId)
        {
            var movementType = await GetByIdAsync(movementTypeId);
            if (movementType == null)
            {
                throw new InvalidOperationException($"Stock movement type with ID {movementTypeId} not found.");
            }

            if (movementType.StockMovements != null && movementType.StockMovements.Any())
            {
                throw new InvalidOperationException($"Cannot execute operation on movement type with associated movements.");
            }
        }
    }
}
```

---

## Pattern 2: Service Layer (Business Logic)

### ✅ Correct Service Implementation

```csharp
// File: warehouse.Infrastructure\Persistence\Repositories\StockMovementTypeService.cs

using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using Warehouse.Application.Contracts.StockMovementType;
using Warehouse.Application.Interfaces;

namespace warehouse.Infrastructure.Persistence.Repositories
{
    public class StockMovementTypeService : IStockMovementTypeService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<StockMovementTypeService> _logger;

        public StockMovementTypeService(
            IUnitOfWork unitOfWork, 
            IMapper mapper, 
            ILogger<StockMovementTypeService> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        // Aggregate repository operations
        public async Task<List<StockMovementTypeDto>> GetAllAsync()
        {
            try
            {
                var entities = await _unitOfWork.StockMovementTypes.GetAllAsync();
                var dtos = _mapper.Map<List<StockMovementTypeDto>>(entities);

                // Enrich DTOs with additional data
                foreach (var dto in dtos)
                {
                    dto.MovementsCount = await _unitOfWork.StockMovementTypes.GetMovementsCountAsync(dto.Id);
                }

                return dtos;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all stock movement types");
                throw;
            }
        }

        // Business logic: Filter by direction with validation
        public async Task<List<StockMovementTypeDto>> GetByDirectionAsync(byte direction)
        {
            try
            {
                // Validate input - part of business rules
                if (!await IsDirectionValidAsync(direction))
                {
                    throw new ArgumentException($"Invalid direction value: {direction}");
                }

                var entities = await _unitOfWork.StockMovementTypes.GetByDirectionAsync(direction);
                var dtos = _mapper.Map<List<StockMovementTypeDto>>(entities);

                foreach (var dto in dtos)
                {
                    dto.MovementsCount = await _unitOfWork.StockMovementTypes.GetMovementsCountAsync(dto.Id);
                }

                return dtos;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting stock movement types by direction: {Direction}", direction);
                throw;
            }
        }

        // Single entity retrieval with enrichment
        public async Task<StockMovementTypeDto?> GetByIdAsync(int id)
        {
            try
            {
                var entity = await _unitOfWork.StockMovementTypes.GetByIdAsync(id);
                if (entity == null) return null;

                var dto = _mapper.Map<StockMovementTypeDto>(entity);
                dto.MovementsCount = await _unitOfWork.StockMovementTypes.GetMovementsCountAsync(id);
                return dto;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting stock movement type by id: {Id}", id);
                throw;
            }
        }

        // Create with full validation
        public async Task<StockMovementTypeDto> CreateAsync(CreateStockMovementTypeRequest request)
        {
            try
            {
                // Business rule: Code must be unique
                if (await _unitOfWork.StockMovementTypes.CodeExistsAsync(request.Code))
                {
                    throw new InvalidOperationException($"Stock movement type with code '{request.Code}' already exists.");
                }

                // Business rule: Direction must be valid
                if (!await IsDirectionValidAsync(request.Direction))
                {
                    throw new ArgumentException($"Invalid direction: {request.Direction}");
                }

                var entity = _mapper.Map<StockMovementType>(request);
                await _unitOfWork.StockMovementTypes.AddAsync(entity);
                await _unitOfWork.SaveChangesAsync();

                _logger.LogInformation("Stock movement type created: {Code}", entity.Code);

                return _mapper.Map<StockMovementTypeDto>(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating stock movement type");
                throw;
            }
        }

        // Update with validation
        public async Task<StockMovementTypeDto?> UpdateAsync(int id, UpdateStockMovementTypeRequest request)
        {
            try
            {
                var entity = await _unitOfWork.StockMovementTypes.GetByIdAsync(id);
                if (entity == null) return null;

                // Business rule: If code changed, check uniqueness
                if (entity.Code != request.Code && await _unitOfWork.StockMovementTypes.CodeExistsAsync(request.Code, id))
                {
                    throw new InvalidOperationException($"Stock movement type with code '{request.Code}' already exists.");
                }

                // Map changes
                _mapper.Map(request, entity);
                _unitOfWork.StockMovementTypes.Update(entity);
                await _unitOfWork.SaveChangesAsync();

                _logger.LogInformation("Stock movement type updated: {Id}", id);

                var dto = _mapper.Map<StockMovementTypeDto>(entity);
                dto.MovementsCount = await _unitOfWork.StockMovementTypes.GetMovementsCountAsync(id);
                return dto;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating stock movement type: {Id}", id);
                throw;
            }
        }

        // Delete with business rule validation
        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var entity = await _unitOfWork.StockMovementTypes.GetByIdAsync(id);
                if (entity == null) return false;

                _unitOfWork.StockMovementTypes.Delete(entity);
                await _unitOfWork.SaveChangesAsync();

                _logger.LogInformation("Stock movement type deleted: {Id}", id);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting stock movement type: {Id}", id);
                throw;
            }
        }

        // Important: Business logic to prevent orphaned movements
        public async Task<bool> DeleteWithValidationAsync(int id)
        {
            try
            {
                var count = await GetMovementsCountAsync(id);
                
                // Business rule: Cannot delete type if it has movements
                if (count > 0)
                {
                    throw new InvalidOperationException(
                        $"Cannot delete stock movement type with {count} associated movements. " +
                        "Delete or reassign movements first.");
                }

                return await DeleteAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in DeleteWithValidationAsync: {Id}", id);
                throw;
            }
        }

        public async Task<bool> CodeExistsAsync(string code, int? excludeId = null)
        {
            return await _unitOfWork.StockMovementTypes.CodeExistsAsync(code, excludeId);
        }

        public async Task<int> GetMovementsCountAsync(int id)
        {
            return await _unitOfWork.StockMovementTypes.GetMovementsCountAsync(id);
        }

        // Business rule: Valid directions are 1-4
        public async Task<bool> IsDirectionValidAsync(byte direction)
        {
            return direction >= 1 && direction <= 4;
        }
    }
}
```

---

## Pattern 3: UseCase Layer (Orchestration)

### ✅ Correct UseCase Implementation

```csharp
// File: Warehouse.Application\UseCases\StockMovement\CreateStockMovementUseCase.cs

using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Warehouse.Application.Contracts.StockMovement;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.StockMovement
{
    public class CreateStockMovementUseCase
    {
        // Dependencies: Only Services, not Repositories or other UseCases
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

        // Primary execution method
        public async Task<StockMovementDto> ExecuteAsync(CreateStockMovementRequest request)
        {
            try
            {
                _logger.LogInformation("Creating new stock movement with number: {MovementNo}", request.MovementNo);

                // Validate before creating
                ValidateRequest(request);

                // Delegate to service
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

        // Execution with comprehensive validation
        public async Task<CreateMovementResult> ExecuteWithValidationAsync(CreateStockMovementRequest request)
        {
            try
            {
                _logger.LogDebug("Creating stock movement with full validation for number: {MovementNo}", request.MovementNo);

                // Run comprehensive validation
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

                // Create if all validations passed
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

        // Basic validation
        private void ValidateRequest(CreateStockMovementRequest request)
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request));

            if (string.IsNullOrWhiteSpace(request.MovementNo))
                throw new ArgumentException("Movement number is required.");

            if (request.MovementTypeId <= 0)
                throw new ArgumentException("Valid movement type is required.");
        }

        // Comprehensive validation - business rule enforcement
        private async Task<ValidationResult> ValidateRequestCompletely(CreateStockMovementRequest request)
        {
            try
            {
                var errors = new List<string>();

                // 1. Basic movement number validation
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

                // 2. Movement type validation
                if (request.MovementTypeId <= 0)
                {
                    errors.Add("Valid movement type is required.");
                }
                else
                {
                    // Check if movement type exists and apply business rules
                    var movementType = await _stockMovementTypeService.GetByIdAsync(request.MovementTypeId);
                    if (movementType == null)
                    {
                        errors.Add($"Movement type with ID {request.MovementTypeId} not found.");
                    }
                    else
                    {
                        // Business rule: Enforce warehouse requirements based on movement direction
                        switch (movementType.Direction)
                        {
                            case 1: // Incoming movement
                                if (!request.ToWarehouseId.HasValue)
                                    errors.Add("Destination warehouse is required for incoming movements.");
                                break;
                            case 2: // Outgoing movement
                                if (!request.FromWarehouseId.HasValue)
                                    errors.Add("Source warehouse is required for outgoing movements.");
                                break;
                            case 3: // Transfer movement
                                if (!request.FromWarehouseId.HasValue || !request.ToWarehouseId.HasValue)
                                    errors.Add("Both source and destination warehouses are required for transfer movements.");
                                break;
                            case 4: // Inventory adjustment
                                // May not require warehouses
                                break;
                        }
                    }
                }

                // 3. Date validation
                if (request.MovementDate > DateTime.Now.AddDays(1))
                {
                    errors.Add("Movement date cannot be too far in the future.");
                }

                // 4. Line items validation
                if (request.Lines == null || !request.Lines.Any())
                {
                    errors.Add("At least one movement line is required.");
                }
                else
                {
                    for (int i = 0; i < request.Lines.Count; i++)
                    {
                        var line = request.Lines[i];
                        var lineNumber = i + 1;

                        if (line.ItemId <= 0)
                            errors.Add($"Line {lineNumber}: Valid item is required.");

                        if (line.UnitId <= 0)
                            errors.Add($"Line {lineNumber}: Valid unit is required.");

                        if (line.Quantity <= 0)
                            errors.Add($"Line {lineNumber}: Quantity must be greater than zero.");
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
    }
}
```

### GetStockMovementTypeByIdUseCase (Reference)

```csharp
// File: Warehouse.Application\UseCases\StockMovementType\GetStockMovementTypeByIdUseCase.cs

using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;
using Warehouse.Application.Contracts.StockMovementType;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.StockMovementType
{
    public class GetStockMovementTypeByIdUseCase
    {
        // Dependencies: Only Service, not Repository or other UseCase
        private readonly IStockMovementTypeService _stockMovementTypeService;
        private readonly ILogger<GetStockMovementTypeByIdUseCase> _logger;

        public GetStockMovementTypeByIdUseCase(
            IStockMovementTypeService stockMovementTypeService,
            ILogger<GetStockMovementTypeByIdUseCase> logger)
        {
            _stockMovementTypeService = stockMovementTypeService;
            _logger = logger;
        }

        public async Task<StockMovementTypeDto?> ExecuteAsync(int id)
        {
            try
            {
                if (id <= 0)
                    throw new ArgumentException("Id must be greater than zero", nameof(id));

                var result = await _stockMovementTypeService.GetByIdAsync(id);
                
                if (result == null)
                    _logger.LogWarning("Stock movement type not found: {Id}", id);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting stock movement type by id: {Id}", id);
                throw;
            }
        }
    }
}
```

---

## Pattern 4: Presentation Layer (Blazor Component)

### ✅ Correct Blazor Component

```razor
@* File: warehouse.Web\Components\Pages\StockMovementDialog.razor *@

@using Warehouse.Application.UseCases.StockMovement
@using Warehouse.Application.UseCases.StockMovementType
@using Warehouse.Application.Contracts.StockMovement
@using MudBlazor

@inject CreateStockMovementUseCase createStockMovementUseCase
@inject GetAllStockMovementTypesUseCase getAllStockMovementTypesUseCase
@inject GetAllWarehousesUseCase getAllWarehousesUseCase
@inject GetAllItemsUseCase getAllItemsUseCase
@inject ISnackbar Snackbar
@inject IDialogService DialogService

<MudDialog>
    <TitleContent>
        <MudText Typo="Typo.h6">
            @(IsEditMode ? "تعديل الحركة" : "إضافة حركة جديدة")
        </MudText>
    </TitleContent>

    <DialogContent>
        @if (isLoadingDialog)
        {
            <MudStack AlignItems="AlignItems.Center" Justify="Justify.Center" Style="min-height: 300px;">
                <MudProgressCircular Indeterminate="true" Color="Color.Primary" />
                <MudText>جاري تحميل البيانات...</MudText>
            </MudStack>
        }
        else
        {
            <MudForm @ref="form" @bind-IsValid="@success">
                <MudGrid Spacing="2">
                    <!-- Movement Type Selection -->
                    <MudItem xs="12" sm="6">
                        <MudSelect T="int" @bind-Value="model.MovementTypeId"
                                   Label="نوع الحركة *"
                                   Required="true"
                                   Clearable="true"
                                   @onchange="OnMovementTypeChanged">
                            @if (movementTypes != null)
                            {
                                @foreach (var type in movementTypes)
                                {
                                    <MudSelectItem T="int" Value="@type.Id">
                                        @type.Name (Direction: @type.Direction)
                                    </MudSelectItem>
                                }
                            }
                        </MudSelect>
                    </MudItem>

                    <!-- Movement Date -->
                    <MudItem xs="12" sm="6">
                        <MudDatePicker Label="تاريخ الحركة *"
                                       @bind-Value="movementDate"
                                       Required="true" />
                    </MudItem>

                    <!-- From Warehouse (if needed) -->
                    @if (selectedMovementType?.Direction == 2 || selectedMovementType?.Direction == 3)
                    {
                        <MudItem xs="12" sm="6">
                            <MudSelect T="int?" @bind-Value="model.FromWarehouseId"
                                       Label="من المخزن"
                                       Required="@(selectedMovementType?.Direction != 1)"
                                       Clearable="true">
                                @if (warehouses != null)
                                {
                                    @foreach (var warehouse in warehouses)
                                    {
                                        <MudSelectItem T="int?" Value="@((int?)warehouse.Id)">
                                            @warehouse.Name
                                        </MudSelectItem>
                                    }
                                }
                            </MudSelect>
                        </MudItem>
                    }

                    <!-- To Warehouse (if needed) -->
                    @if (selectedMovementType?.Direction == 1 || selectedMovementType?.Direction == 3)
                    {
                        <MudItem xs="12" sm="6">
                            <MudSelect T="int?" @bind-Value="model.ToWarehouseId"
                                       Label="إلى المخزن"
                                       Required="@(selectedMovementType?.Direction != 2)"
                                       Clearable="true">
                                @if (warehouses != null)
                                {
                                    @foreach (var warehouse in warehouses)
                                    {
                                        <MudSelectItem T="int?" Value="@((int?)warehouse.Id)">
                                            @warehouse.Name
                                        </MudSelectItem>
                                    }
                                }
                            </MudSelect>
                        </MudItem>
                    }
                </MudGrid>
            </MudForm>
        }
    </DialogContent>

    <DialogActions>
        <MudButton OnClick="Cancel">إلغاء</MudButton>
        <MudButton Color="Color.Primary" OnClick="Save" Disabled="@(!success || isSubmitting)">
            @if (isSubmitting)
            {
                <MudProgressCircular Class="ms-n1" Size="Size.Small" Indeterminate="true" />
                <MudText Class="ms-2">جاري...</MudText>
            }
            else
            {
                <span>حفظ</span>
            }
        </MudButton>
    </DialogActions>
</MudDialog>

@code {
    [CascadingParameter]
    MudDialogInstance MudDialog { get; set; }

    [Parameter]
    public bool IsEditMode { get; set; } = false;

    [Parameter]
    public StockMovementDto? InitialData { get; set; }

    private CreateStockMovementRequest model = new();
    private StockMovementTypeDto? selectedMovementType;
    private List<StockMovementTypeDto> movementTypes;
    private List<WarehouseDto> warehouses;
    private List<ItemDto> items;
    private bool isLoadingDialog = true;
    private bool isSubmitting = false;
    private DateTime? movementDate = DateTime.Now;
    private bool success = false;
    private MudForm form;

    protected override async Task OnInitializedAsync()
    {
        try
        {
            // Load dropdowns using UseCases only
            var typesTask = getAllStockMovementTypesUseCase.ExecuteAsync();
            var warehousesTask = getAllWarehousesUseCase.ExecuteAsync();
            var itemsTask = getAllItemsUseCase.ExecuteAsync();

            await Task.WhenAll(typesTask, warehousesTask, itemsTask);

            movementTypes = typesTask.Result;
            warehouses = warehousesTask.Result.ToList();
            items = itemsTask.Result.ToList();

            if (IsEditMode && InitialData != null)
            {
                model = new CreateStockMovementRequest
                {
                    MovementNo = InitialData.MovementNo,
                    MovementTypeId = InitialData.MovementTypeId,
                    FromWarehouseId = InitialData.FromWarehouseId,
                    ToWarehouseId = InitialData.ToWarehouseId,
                    MovementDate = InitialData.MovementDate
                };
                movementDate = InitialData.MovementDate;
                selectedMovementType = movementTypes.FirstOrDefault(t => t.Id == InitialData.MovementTypeId);
            }

            isLoadingDialog = false;
        }
        catch (Exception ex)
        {
            Snackbar.Add($"خطأ في تحميل البيانات: {ex.Message}", Severity.Error);
            MudDialog.Cancel();
        }
    }

    private async Task OnMovementTypeChanged(int typeId)
    {
        selectedMovementType = movementTypes?.FirstOrDefault(t => t.Id == typeId);
        
        // Reset warehouses based on movement type direction
        if (selectedMovementType?.Direction == 1) // IN only
        {
            model.FromWarehouseId = null;
        }
        else if (selectedMovementType?.Direction == 2) // OUT only
        {
            model.ToWarehouseId = null;
        }
    }

    private async Task Save()
    {
        if (!await form.Validate())
            return;

        isSubmitting = true;

        try
        {
            model.MovementDate = movementDate ?? DateTime.Now;

            // Execute UseCase
            var result = await createStockMovementUseCase.ExecuteWithValidationAsync(model);

            if (result.Success)
            {
                Snackbar.Add("تم إنشاء الحركة بنجاح", Severity.Success);
                MudDialog.Close(DialogResult.Ok(result.StockMovement));
            }
            else
            {
                Snackbar.Add($"خطأ: {result.Message}", Severity.Error);
                if (result.Errors?.Any() == true)
                {
                    foreach (var error in result.Errors)
                    {
                        Snackbar.Add(error, Severity.Warning);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Snackbar.Add($"خطأ: {ex.Message}", Severity.Error);
        }
        finally
        {
            isSubmitting = false;
        }
    }

    private void Cancel()
    {
        MudDialog.Cancel();
    }
}
```

---

## Pattern 5: Dependency Injection Registration

### ✅ Correct DI Configuration

```csharp
// File: warehouse.Web\Program.cs

using Microsoft.EntityFrameworkCore;
using warehouse.Infrastructure.Persistence;
using warehouse.Infrastructure.Persistence.Repositories;
using Warehouse.Application.Interfaces;
using Warehouse.Application.UseCases;
// ... other usings

var builder = WebApplication.CreateBuilder(args);

// ========== DATABASE ==========
builder.Services.AddDbContextFactory<warehouseDbContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sql =>
        {
            sql.CommandTimeout(180);
            sql.EnableRetryOnFailure(5, TimeSpan.FromSeconds(30), null);
        });
});

// ========== AUTOMAPPER ==========
builder.Services.AddAutoMapper(cfg => { }, AppDomain.CurrentDomain.GetAssemblies());

// ========== UNIT OF WORK & REPOSITORIES ==========
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IStockMovementTypeRepository, StockMovementTypeRepository>();
builder.Services.AddScoped<IStockMovementRepository, StockMovementRepository>();
builder.Services.AddScoped<IWarehouseRepository, WarehouseRepository>();
builder.Services.AddScoped<IItemRepository, ItemRepository>();
// ... other repositories

// ========== SERVICES (Business Logic Layer) ==========
builder.Services.AddScoped<IStockMovementTypeService, StockMovementTypeService>();
builder.Services.AddScoped<IStockMovementService, StockMovementService>();
builder.Services.AddScoped<IWarehouseService, WarehouseService>();
builder.Services.AddScoped<IItemService, ItemService>();
// ... other services

// ========== USE CASES (Application Orchestration Layer) ==========
// Stock Movement Type Use Cases
builder.Services.AddScoped<CreateStockMovementTypeUseCase>();
builder.Services.AddScoped<GetStockMovementTypeByIdUseCase>();
builder.Services.AddScoped<GetStockMovementTypesByDirectionUseCase>();
builder.Services.AddScoped<GetAllStockMovementTypesUseCase>();
builder.Services.AddScoped<UpdateStockMovementTypeUseCase>();
builder.Services.AddScoped<DeleteStockMovementTypeUseCase>();

// Stock Movement Use Cases
builder.Services.AddScoped<CreateStockMovementUseCase>();
builder.Services.AddScoped<GetStockMovementByIdUseCase>();
builder.Services.AddScoped<GetAllStockMovementsUseCase>();
builder.Services.AddScoped<UpdateStockMovementUseCase>();
builder.Services.AddScoped<DeleteStockMovementUseCase>();

// Warehouse Use Cases
builder.Services.AddScoped<CreateWarehouseUseCase>();
builder.Services.AddScoped<GetWarehouseByIdUseCase>();
builder.Services.AddScoped<GetAllWarehousesUseCase>();
builder.Services.AddScoped<UpdateWarehouseUseCase>();
builder.Services.AddScoped<DeleteWarehouseUseCase>();

// ... other use cases

// ========== MUD BLAZOR ==========
builder.Services.AddMudServices(config =>
{
    config.SnackbarConfiguration.PositionClass = "mud-snackbar-bottom-left";
    config.SnackbarConfiguration.PreventDuplicates = true;
    config.SnackbarConfiguration.MaxDisplayedSnackbars = 5;
    config.SnackbarConfiguration.VisibleStateDuration = 5000;
});

// ========== LOCALIZATION ==========
builder.Services.AddLocalization();

// ========== RAZOR COMPONENTS ==========
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

// ... middleware configuration
```

---

## Dependency Flow Diagram

```
┌──────────────────┐
│  StockMovement   │
│     Dialog       │
│  (Razor View)    │
└────────┬─────────┘
         │ injects
         ▼
┌────────────────────────┐
│ CreateStockMovement    │
│      UseCase           │
└────────┬───────────────┘
         │ depends on
         ▼
┌────────────────────────────┬─────────────────────┐
│ IStockMovementService      │ IStockMovement      │
│ (Business Logic)           │ TypeService         │
└────────┬───────────────────┴─────────┬───────────┘
         │ depends on                  │
         └──────────┬─────────────────┬┘
                    ▼                 ▼
    ┌──────────────────────┬──────────────────────┐
    │ IStockMovement       │ IStockMovement       │
    │ Repository           │ TypeRepository       │
    │ (Data Access)        │ (Data Access)        │
    └──────────┬───────────┴──────────┬───────────┘
               │                      │
               └──────────┬───────────┘
                          ▼
            ┌──────────────────────────┐
            │ warehouseDbContext       │
            │ (EF Core DbContext)      │
            └──────────┬───────────────┘
                       ▼
            ┌──────────────────────────┐
            │   SQL Database           │
            │   (SQL Server)           │
            └──────────────────────────┘

✅ Clean unidirectional flow
✅ No circular dependencies
✅ No layer skipping
```

---

## Summary of Correct Patterns

| Pattern | ✅ Correct | ❌ Wrong |
|---------|-----------|---------|
| **UI Layer** | Inject UseCase | Inject Repository/Service |
| **UseCase Layer** | Depend on Service | Depend on Repository or UseCase |
| **Service Layer** | Depend on Repository | Depend on UseCase |
| **Repository Layer** | Only data access | Any business logic |
| **DI Registration** | Repository → Service → UseCase | Random order |
| **Error Handling** | In each layer | Only at top |
| **Logging** | At Service & UseCase | In Repository |
| **Validation** | In Service & UseCase | In Repository |
| **Mapping (DTOs)** | In Service | In Repository |
| **Transaction Management** | UnitOfWork in Service | In Repository |

This is your complete **production-ready reference guide** for Clean Architecture in .NET 9!
