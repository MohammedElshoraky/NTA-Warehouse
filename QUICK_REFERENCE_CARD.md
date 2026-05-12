# 🚀 Quick Reference Card - Clean Architecture Cheat Sheet

## The Problem ❌ → The Solution ✅

| Issue | Before | After |
|-------|--------|-------|
| **UseCase dependency** | Injected `IStockMovementTypeRepository` | Injected `IStockMovementTypeService` |
| **Data access in UseCase** | Called `_repo.GetByIdAsync()` | Calls `_service.GetByIdAsync()` |
| **Null reference** | Missing service in validation | Service properly injected |
| **Layer violation** | UseCase → Repository | UseCase → Service → Repository |

---

## Layer Responsibilities (Remember This!) 📋

```
┌─────────────────────────────────────────────────┐
│ PRESENTATION (UI / Blazor)                      │
│ • Display data                                   │
│ • Call UseCase.ExecuteAsync()                    │
│ • DON'T: Access Repository or Service directly  │
└─────────────────────────────────────────────────┘
                      ↓
┌─────────────────────────────────────────────────┐
│ USE CASE (Business Orchestration)              │
│ • Coordinate services                           │
│ • Logging & error handling                      │
│ • DON'T: Access Repository directly             │
│ • DON'T: Call other UseCases                    │
└─────────────────────────────────────────────────┘
                      ↓
┌─────────────────────────────────────────────────┐
│ SERVICE (Business Logic)                        │
│ • Validate input                                │
│ • Apply business rules                          │
│ • Transform to DTOs                             │
│ • Coordinate repositories                       │
│ • Use UnitOfWork for transactions               │
└─────────────────────────────────────────────────┘
                      ↓
┌─────────────────────────────────────────────────┐
│ REPOSITORY (Data Access)                        │
│ • CRUD operations                               │
│ • Query with EF Core                            │
│ • DON'T: Add business logic                     │
│ • DON'T: Validation                             │
└─────────────────────────────────────────────────┘
                      ↓
┌─────────────────────────────────────────────────┐
│ DATABASE (SQL Server)                           │
└─────────────────────────────────────────────────┘
```

---

## Dependency Injection Order 📍

**Register in Program.cs in this order:**

```csharp
// 1. REPOSITORY LAYER
builder.Services.AddScoped<IStockMovementTypeRepository, StockMovementTypeRepository>();

// 2. SERVICE LAYER (depends on Repository)
builder.Services.AddScoped<IStockMovementTypeService, StockMovementTypeService>();

// 3. USE CASE LAYER (depends on Service)
builder.Services.AddScoped<CreateStockMovementUseCase>();
```

---

## Constructor Injection Pattern ✅

### ❌ Wrong
```csharp
public class CreateStockMovementUseCase
{
    private readonly IStockMovementTypeRepository repo; // ❌ WRONG
}
```

### ✅ Correct
```csharp
public class CreateStockMovementUseCase
{
    private readonly IStockMovementTypeService service; // ✅ CORRECT
    
    public CreateStockMovementUseCase(
        IStockMovementTypeService stockMovementTypeService,
        ILogger<CreateStockMovementUseCase> logger)
    {
        service = stockMovementTypeService;
    }
}
```

---

## What to Inject at Each Layer 🎯

| Layer | What to Inject | Example |
|-------|---|---|
| **Presentation (UI)** | UseCase only | `@inject CreateStockMovementUseCase` |
| **UseCase** | Service + Logger | `IStockMovementService`, `ILogger<T>` |
| **Service** | Repository + Mapper + Logger | `IUnitOfWork`, `IMapper`, `ILogger<T>` |
| **Repository** | DbContext only | `warehouseDbContext` |

---

## Method Call Chain 🔗

```
✅ CORRECT CHAIN

[Razor Component]
    ↓ calls
createStockMovementUseCase.ExecuteAsync(request)
    ↓ calls
_stockMovementService.CreateAsync(request)
    ↓ calls
_unitOfWork.StockMovements.GetByIdAsync(id)
    ↓ queries
DbContext.Set<StockMovement>()
    ↓ executes
SELECT * FROM StockMovements WHERE Id = @id
```

❌ **WRONG:** Skipping layers or calling UseCase from UseCase

---

## Common Mistakes 🚫

### Mistake 1: UseCase Depending on UseCase
```csharp
❌ WRONG
public class CreateStockMovementUseCase
{
    private readonly GetStockMovementTypeByIdUseCase _typeUseCase;
}

✅ CORRECT
public class CreateStockMovementUseCase
{
    private readonly IStockMovementTypeService _typeService;
}
```

### Mistake 2: UI Accessing Repository
```csharp
❌ WRONG
@inject IStockMovementTypeRepository repository
<button @onclick="@(async () => await repository.GetAllAsync())">Load</button>

✅ CORRECT
@inject GetAllStockMovementTypesUseCase getAllUseCase
<button @onclick="@(async () => await getAllUseCase.ExecuteAsync())">Load</button>
```

### Mistake 3: Repository Having Business Logic
```csharp
❌ WRONG
public async Task<bool> CanDeleteAsync(int id)
{
    var type = await GetByIdAsync(id);
    if (type.StockMovements.Any()) return false; // ❌ Business rule in repo
    return true;
}

✅ CORRECT (In Service)
public async Task<bool> CanDeleteAsync(int id)
{
    var count = await _unitOfWork.StockMovementTypes.GetMovementsCountAsync(id);
    if (count > 0) return false; // ✅ Business rule in service
    return true;
}
```

### Mistake 4: Not Registering Dependencies
```csharp
❌ WRONG
// Not registered in Program.cs
builder.Services.AddScoped<IStockMovementTypeService, StockMovementTypeService>();

✅ CORRECT
builder.Services.AddScoped<IStockMovementTypeService, StockMovementTypeService>();
```

---

## Validation Location 🔍

| Type of Validation | Where | Why |
|---|---|---|
| **Input format** | UseCase | First line of defense |
| **Business rules** | Service | Domain knowledge |
| **Data existence** | Repository | Queries database |

---

## Testing Pyramid 🎲

```
              ▲
             ╱ ╲
            ╱   ╲ End-to-End Tests (Few)
           ╱     ╲ (Full workflow)
          ╱───────╲
         ╱         ╲
        ╱           ╱ Integration Tests (Medium)
       ╱           ╱  (UseCase → Service → Repo)
      ╱───────────╱
     ╱           ╱ Unit Tests (Many)
    ╱───────────╱  (Each layer isolated)
   ╱───────────╱
  └───────────┘

Test each layer separately, then together!
```

---

## Quick Checklist for New Features ✅

When adding a new feature:

- [ ] Create Repository interface in `Warehouse.Application\Interfaces\`
- [ ] Implement Repository in `warehouse.Infrastructure\Persistence\Repositories\`
- [ ] Create Service interface in `Warehouse.Application\Interfaces\`
- [ ] Implement Service in `warehouse.Infrastructure\Persistence\Repositories\`
- [ ] Create UseCase in `Warehouse.Application\UseCases\YourFeature\`
- [ ] Register all in `Program.cs` (Repository → Service → UseCase)
- [ ] Inject UseCase in Razor component
- [ ] Test all layers
- [ ] Verify no NullReferenceExceptions

---

## If You Get NullReferenceException 🐛

1. **Check DI registration** - Is the dependency registered in `Program.cs`?
2. **Check constructor** - Is the dependency in the constructor?
3. **Check assignment** - Is it assigned to a field? (`this._field = field;`)
4. **Check usage** - Are you calling the method with await?
5. **Check layer** - Is it the right type? (Service not Repository, etc.)

---

## Performance Tips ⚡

- ✅ Use `AsNoTracking()` for read-only queries
- ✅ Use `Include()` to avoid N+1 queries
- ✅ Use `async/await` for I/O operations
- ✅ Use UnitOfWork for single SaveChanges
- ✅ Add caching for frequently accessed data
- ❌ Don't call repositories in loops
- ❌ Don't load all records if you need only few

---

## Security Tips 🔒

- ✅ Validate input in UseCase
- ✅ Enforce business rules in Service
- ✅ Use EF Core parameterized queries (automatic)
- ✅ Add authorization in UseCase
- ✅ Log all important operations
- ❌ Don't trust user input
- ❌ Don't expose entity models directly to UI

---

## .NET 9 Specific Tips 🚀

- ✅ Use top-level statements in Program.cs
- ✅ Use nullable reference types (`#nullable enable`)
- ✅ Use records for DTOs
- ✅ Use async Main in Program.cs
- ✅ Use dependency injection scopes (Scoped for most services)
- ✅ Use minimal APIs for simple endpoints

---

## One-Minute Summary ⏱️

```
CLEAN ARCHITECTURE = Layered Design

┌─────────────────┐
│ UI (Razor)      │─→ Only injects UseCase
├─────────────────┤
│ UseCase         │─→ Only depends on Service
├─────────────────┤
│ Service         │─→ Only depends on Repository
├─────────────────┤
│ Repository      │─→ Only depends on DbContext
├─────────────────┤
│ Database        │─→ The data store
└─────────────────┘

Key: No layer skipping, no circular deps, no UseCase→UseCase
```

---

## Your Fix in One Picture 📸

```
BEFORE: ❌ Broken
CreateStockMovementUseCase
└── IStockMovementTypeRepository (wrong layer!)
    └── NullReferenceException

AFTER: ✅ Fixed
CreateStockMovementUseCase
└── IStockMovementTypeService (correct layer!)
    └── IStockMovementTypeRepository
        └── Database (works!)
```

---

## Keep This In Your Code 💾

```csharp
// Template for new UseCase
public class YourNewUseCase
{
    private readonly IYourService _service;        // ✅ Inject Service
    private readonly ILogger<YourNewUseCase> _logger;

    public YourNewUseCase(
        IYourService service,
        ILogger<YourNewUseCase> logger)
    {
        _service = service;
        _logger = logger;
    }

    public async Task<YourDto> ExecuteAsync(YourRequest request)
    {
        try
        {
            _logger.LogInformation("Executing {UseCase}", nameof(YourNewUseCase));
            
            var result = await _service.DoSomethingAsync(request);
            
            _logger.LogInformation("Successfully executed {UseCase}", nameof(YourNewUseCase));
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in {UseCase}", nameof(YourNewUseCase));
            throw;
        }
    }
}

// Register in Program.cs
builder.Services.AddScoped<YourService>();
builder.Services.AddScoped<YourNewUseCase>();
```

---

**TL;DR:** UseCase → Service → Repository → Database. No shortcuts. Register all. Inject right type. Done! ✅
