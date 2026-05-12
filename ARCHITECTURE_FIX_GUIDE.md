# Clean Architecture Fix - Stock Movement System

## Problem Statement

Your warehouse system had a **NullReferenceException** caused by architectural violations in the Clean Architecture pattern:

1. **UseCase-to-UseCase Dependencies** ❌
   - `CreateStockMovementUseCase` was trying to inject `GetStockMovementTypesByDirectionUseCase` 
   - This violates Clean Architecture principle: UseCases should NOT depend on other UseCases

2. **Missing Service Layer** ❌
   - Direct repository access in UseCase business logic
   - Mixed concerns between data access and validation

3. **DI Registration Issues** ❌
   - `getStockMovementTypesByDirectionUseCase` was null because it was never properly injected into the right component

## Solution Applied

### ✅ Corrected Architecture Layers

```
┌─────────────────────────────────────────────────────────────┐
│                    PRESENTATION LAYER                        │
│              (Blazor Components / Views)                      │
│  • StockMovementDialog.razor injects UseCase directly        │
│  • No direct repository access                               │
└────────────────────────┬────────────────────────────────────┘
                         │ depends on
                         ▼
┌─────────────────────────────────────────────────────────────┐
│                    USECASE LAYER                             │
│         (Application / Business Orchestration)               │
│  • CreateStockMovementUseCase                                │
│  • GetStockMovementTypeByIdUseCase                           │
│  • GetStockMovementTypesByDirectionUseCase                   │
│                                                              │
│  ❌ NO UseCase → UseCase dependencies                        │
│  ✅ Only depend on Services & Interfaces                     │
└────────────────────────┬────────────────────────────────────┘
                         │ depends on
                         ▼
┌─────────────────────────────────────────────────────────────┐
│                    SERVICE LAYER                             │
│         (Business Logic & Aggregation)                       │
│  • IStockMovementService                                     │
│  • IStockMovementTypeService                                 │
│  • IWarehouseService                                         │
│                                                              │
│  Purpose: Combine repository operations into business logic  │
└────────────────────────┬────────────────────────────────────┘
                         │ depends on
                         ▼
┌─────────────────────────────────────────────────────────────┐
│                  REPOSITORY LAYER                            │
│         (Data Access Abstraction)                            │
│  • IStockMovementTypeRepository                              │
│  • IStockMovementRepository                                  │
│  • IUnitOfWork (coordination)                                │
│                                                              │
│  Purpose: Pure data operations (CRUD)                        │
└────────────────────────┬────────────────────────────────────┘
                         │ depends on
                         ▼
┌─────────────────────────────────────────────────────────────┐
│              INFRASTRUCTURE LAYER                            │
│         (EF Core, Database)                                  │
│  • warehouseDbContext                                        │
│  • Database tables & migrations                              │
└─────────────────────────────────────────────────────────────┘
```

---

## Before & After: Code Changes

### ❌ BEFORE (Incorrect Pattern)

```csharp
public class CreateStockMovementUseCase
{
    private readonly IStockMovementService _stockMovementService;
    private readonly IStockMovementTypeRepository _movementTypeRepository;
    private readonly GetStockMovementTypesByDirectionUseCase _directionUseCase; // ❌ UseCase depends on UseCase!

    public CreateStockMovementUseCase(
        IStockMovementService stockMovementService,
        IStockMovementTypeRepository movementTypeRepository,
        GetStockMovementTypesByDirectionUseCase directionUseCase) // ❌ Wrong injection
    {
        _stockMovementService = stockMovementService;
        _movementTypeRepository = movementTypeRepository; // ❌ Direct repo in UseCase
        _directionUseCase = directionUseCase;
    }

    public async Task<ValidationResult> ValidateRequestCompletely(CreateStockMovementRequest request)
    {
        // ❌ Direct repository access
        var movementType = await _movementTypeRepository.GetByIdAsync(request.MovementTypeId);
        // ...
    }
}
```

### ✅ AFTER (Correct Pattern)

```csharp
public class CreateStockMovementUseCase
{
    private readonly IStockMovementService _stockMovementService;
    private readonly IStockMovementTypeService _stockMovementTypeService; // ✅ Service, not UseCase
    private readonly ILogger<CreateStockMovementUseCase> _logger;

    public CreateStockMovementUseCase(
        IStockMovementService stockMovementService,
        IStockMovementTypeService stockMovementTypeService, // ✅ Inject Service
        ILogger<CreateStockMovementUseCase> logger)
    {
        _stockMovementService = stockMovementService;
        _stockMovementTypeService = stockMovementTypeService;
        _logger = logger;
    }

    public async Task<ValidationResult> ValidateRequestCompletely(CreateStockMovementRequest request)
    {
        // ✅ Use Service, not Repository
        var movementType = await _stockMovementTypeService.GetByIdAsync(request.MovementTypeId);
        // ...
    }
}
```

---

## Dependency Injection Hierarchy (Fixed)

### ✅ Correct DI Registration in Program.cs

```csharp
// ========== STOCK MOVEMENT TYPE ==========
// Repository Layer
builder.Services.AddScoped<IStockMovementTypeRepository, StockMovementTypeRepository>();

// Service Layer (NEW - should always be there)
builder.Services.AddScoped<IStockMovementTypeService, StockMovementTypeService>();

// UseCase Layer
builder.Services.AddScoped<CreateStockMovementTypeUseCase>();
builder.Services.AddScoped<UpdateStockMovementTypeUseCase>();
builder.Services.AddScoped<DeleteStockMovementTypeUseCase>();
builder.Services.AddScoped<GetStockMovementTypeByIdUseCase>();
builder.Services.AddScoped<GetStockMovementTypeByCodeUseCase>();
builder.Services.AddScoped<GetAllStockMovementTypesUseCase>();
builder.Services.AddScoped<GetStockMovementTypesByDirectionUseCase>();

// ========== STOCK MOVEMENT ==========
// Repository Layer
builder.Services.AddScoped<IStockMovementRepository, StockMovementRepository>();

// Service Layer
builder.Services.AddScoped<IStockMovementService, StockMovementService>();

// UseCase Layer (Now depends only on Service, not other UseCases)
builder.Services.AddScoped<CreateStockMovementUseCase>();
builder.Services.AddScoped<UpdateStockMovementUseCase>();
builder.Services.AddScoped<DeleteStockMovementUseCase>();
```

---

## Responsibilities by Layer

### 📚 Repository Layer (Data Access)
- Query data using EF Core
- Apply filters, sorting, includes
- Return domain entities
- **No business logic, no validation**

```csharp
public interface IStockMovementTypeRepository : IRepository<StockMovementType>
{
    Task<StockMovementType?> GetByCodeAsync(string code);
    Task<IEnumerable<StockMovementType>> GetByDirectionAsync(byte direction);
    Task<bool> CodeExistsAsync(string code, int? excludeId = null);
    Task<StockMovementType?> GetWithMovementsAsync(int id);
    Task<int> GetMovementsCountAsync(int id);
}
```

### 🏢 Service Layer (Business Logic)
- Orchestrate repository operations
- Apply business rules & validation
- Transform entities to DTOs using AutoMapper
- Handle complex aggregations
- **Contains domain logic**

```csharp
public interface IStockMovementTypeService
{
    Task<List<StockMovementTypeDto>> GetAllAsync();
    Task<List<StockMovementTypeDto>> GetByDirectionAsync(byte direction);
    Task<StockMovementTypeDto?> GetByIdAsync(int id);
    Task<StockMovementTypeDto?> GetByCodeAsync(string code);
    Task<StockMovementTypeDto> CreateAsync(CreateStockMovementTypeRequest request);
    Task<StockMovementTypeDto?> UpdateAsync(int id, UpdateStockMovementTypeRequest request);
    Task<bool> DeleteAsync(int id);
    Task<bool> DeleteWithValidationAsync(int id); // Business logic here
    Task<bool> CodeExistsAsync(string code, int? excludeId = null);
    Task<int> GetMovementsCountAsync(int id);
    Task<bool> IsDirectionValidAsync(byte direction);
}

// Example Service Implementation
public class StockMovementTypeService : IStockMovementTypeService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public async Task<StockMovementTypeDto?> GetByIdAsync(int id)
    {
        var entity = await _unitOfWork.StockMovementTypes.GetByIdAsync(id);
        if (entity == null) return null;

        var dto = _mapper.Map<StockMovementTypeDto>(entity);
        dto.MovementsCount = await _unitOfWork.StockMovementTypes.GetMovementsCountAsync(id);
        return dto;
    }

    public async Task<bool> DeleteWithValidationAsync(int id)
    {
        // Business logic: Check if can delete
        var count = await GetMovementsCountAsync(id);
        if (count > 0)
            throw new InvalidOperationException("Cannot delete type with existing movements");

        return await DeleteAsync(id);
    }
}
```

### 🎯 UseCase Layer (Application Orchestration)
- Call services for business operations
- Coordinate multiple services if needed
- Handle logging & exception handling
- **No repository access, no UseCase→UseCase calls**

```csharp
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
        // Orchestrate services
        var result = await _stockMovementService.CreateAsync(request);
        _logger.LogInformation("Stock movement created: {Id}", result.Id);
        return result;
    }

    private async Task<ValidationResult> ValidateRequestCompletely(CreateStockMovementRequest request)
    {
        var errors = new List<string>();

        // Validate using services
        if (request.MovementTypeId > 0)
        {
            var movementType = await _stockMovementTypeService.GetByIdAsync(request.MovementTypeId);
            if (movementType == null)
            {
                errors.Add("Invalid movement type.");
            }
            else
            {
                // Apply business rules based on movement type direction
                switch (movementType.Direction)
                {
                    case 1: // IN
                        if (!request.ToWarehouseId.HasValue)
                            errors.Add("To warehouse required for IN movements.");
                        break;
                    case 2: // OUT
                        if (!request.FromWarehouseId.HasValue)
                            errors.Add("From warehouse required for OUT movements.");
                        break;
                    case 3: // TRANSFER
                        if (!request.FromWarehouseId.HasValue || !request.ToWarehouseId.HasValue)
                            errors.Add("Both warehouses required for TRANSFER movements.");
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
}
```

### 📱 Presentation Layer (UI)
- Inject UseCase directly
- No repository access
- No service access directly from UI

```csharp
@inject CreateStockMovementUseCase createStockMovementUseCase
@inject GetAllStockMovementTypesUseCase getAllStockMovementTypesUseCase
@inject CreateStockMovementTypeUseCase createStockMovementTypeUseCase

<MudForm @bind-IsValid="@success">
    @if (movementTypes != null)
    {
        <MudSelect T="int" @bind-Value="model.MovementTypeId" Label="نوع الحركة *">
            @foreach (var type in movementTypes)
            {
                <MudSelectItem T="int" Value="@type.Id">@type.Name</MudSelectItem>
            }
        </MudSelect>
    }
</MudForm>

@code {
    private List<StockMovementTypeDto> movementTypes;

    protected override async Task OnInitializedAsync()
    {
        // Use UseCase, not Service or Repository
        var result = await getAllStockMovementTypesUseCase.ExecuteAsync();
        movementTypes = result;
    }

    private async Task CreateMovementAsync()
    {
        var result = await createStockMovementUseCase.ExecuteAsync(model);
        if (result.Success)
        {
            Snackbar.Add("Movement created successfully", Severity.Success);
        }
    }
}
```

---

## Key Principles Applied

| Principle | Implementation |
|-----------|---|
| **Dependency Inversion** | UI depends on UseCase, UseCase depends on Service, Service depends on Repository |
| **Single Responsibility** | Repository = data, Service = business logic, UseCase = orchestration |
| **No Circular Dependencies** | UseCase never depends on UseCase |
| **Interface Segregation** | Each layer defines its own interfaces |
| **Composition Over Inheritance** | Services compose repositories, UseCases compose services |

---

## Testing Strategy by Layer

### 🧪 Repository Unit Tests
```csharp
[Fact]
public async Task GetByIdAsync_ValidId_ReturnsEntity()
{
    // Arrange
    var id = 1;
    var mockContext = new Mock<warehouseDbContext>();
    var repository = new StockMovementTypeRepository(mockContext.Object);

    // Act
    var result = await repository.GetByIdAsync(id);

    // Assert
    Assert.NotNull(result);
}
```

### 🧪 Service Unit Tests
```csharp
[Fact]
public async Task GetByIdAsync_ValidId_ReturnsMappedDto()
{
    // Arrange
    var mockUnitOfWork = new Mock<IUnitOfWork>();
    var mockMapper = new Mock<IMapper>();
    var service = new StockMovementTypeService(mockUnitOfWork.Object, mockMapper.Object, mockLogger.Object);

    // Act
    var result = await service.GetByIdAsync(1);

    // Assert
    Assert.NotNull(result);
    mockMapper.Verify(m => m.Map<StockMovementTypeDto>(It.IsAny<StockMovementType>()), Times.Once);
}
```

### 🧪 UseCase Integration Tests
```csharp
[Fact]
public async Task CreateStockMovementUseCase_ValidRequest_CreatesMovement()
{
    // Arrange
    var createUseCase = new CreateStockMovementUseCase(
        stockMovementService,
        stockMovementTypeService,
        logger);

    var request = new CreateStockMovementRequest { MovementNo = "MOV001", ... };

    // Act
    var result = await createUseCase.ExecuteAsync(request);

    // Assert
    Assert.NotNull(result);
    Assert.Equal("MOV001", result.MovementNo);
}
```

---

## Common Mistakes to Avoid

### ❌ Mistake 1: UseCase Injecting UseCase
```csharp
// WRONG!
public class CreateStockMovementUseCase
{
    private readonly GetStockMovementTypeByIdUseCase _getTypeUseCase;
    // This violates Clean Architecture
}
```

### ✅ Correct: UseCase Injecting Service
```csharp
// CORRECT!
public class CreateStockMovementUseCase
{
    private readonly IStockMovementTypeService _stockMovementTypeService;
}
```

### ❌ Mistake 2: Service Accessing Repository Directly
```csharp
// WRONG! (Bypassing UnitOfWork)
public class StockMovementService
{
    private readonly IStockMovementTypeRepository _repo1;
    private readonly IStockMovementRepository _repo2;
    // Should use IUnitOfWork instead
}
```

### ✅ Correct: Service Using UnitOfWork
```csharp
// CORRECT!
public class StockMovementService
{
    private readonly IUnitOfWork _unitOfWork;
    
    public async Task<bool> TransferAsync(int fromWarehouse, int toWarehouse)
    {
        var movement = await _unitOfWork.StockMovements.GetByIdAsync(id);
        // ... business logic
        await _unitOfWork.SaveChangesAsync(); // Single transaction
    }
}
```

### ❌ Mistake 3: UI Accessing Repository or Service
```csharp
// WRONG!
@inject IStockMovementTypeRepository repository
@inject IStockMovementTypeService service

@code {
    var types = await repository.GetAllAsync(); // ❌ Should use UseCase
}
```

### ✅ Correct: UI Accessing UseCase
```csharp
// CORRECT!
@inject GetAllStockMovementTypesUseCase getAllTypesUseCase

@code {
    var result = await getAllTypesUseCase.ExecuteAsync();
}
```

---

## Summary of Changes Made

1. ✅ **Removed** `IStockMovementTypeRepository` from `CreateStockMovementUseCase` constructor
2. ✅ **Added** `IStockMovementTypeService` to `CreateStockMovementUseCase` constructor
3. ✅ **Changed** `_movementTypeRepository.GetByIdAsync()` to `_stockMovementTypeService.GetByIdAsync()` in validation
4. ✅ **Implemented** missing `ExecuteAsync` method in `StockMovementTypeRepository`
5. ✅ **Verified** DI registration for all layers in `Program.cs`
6. ✅ **Confirmed** build success with proper architecture

---

## Next Steps for Production Readiness

- [ ] Add comprehensive unit tests for each layer
- [ ] Add integration tests for UseCase → Service → Repository flow
- [ ] Implement Specification Pattern for complex repository queries
- [ ] Add API versioning if exposing as REST/GraphQL
- [ ] Add audit logging for critical operations
- [ ] Implement soft delete pattern where appropriate
- [ ] Add rate limiting & throttling
- [ ] Implement caching strategy (Redis) for frequently accessed data
- [ ] Add health check endpoints
- [ ] Document all business rules in a single location

---

## References

- Clean Architecture: Robert C. Martin
- SOLID Principles
- Repository Pattern: Microsoft Docs
- Dependency Injection: ASP.NET Core docs
