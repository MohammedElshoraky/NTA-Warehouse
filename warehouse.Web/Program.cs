using AutoMapper;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using MudBlazor;
using MudBlazor.Services;
using System.Security.Claims;
using warehouse.Infrastructure.Persistence;
using warehouse.Infrastructure.Persistence.Repositories;
using warehouse.Infrastructure.Persistence.Services;
using warehouse.Infrastructure.Security;
using warehouse.Web.Components;
using warehouse.Web.Components.Services;
using Warehouse.Application.Contracts.ItemCategory;
using Warehouse.Application.Contracts.Warehouse;
using Warehouse.Application.Interfaces;
using Warehouse.Application.UseCases;
using Warehouse.Application.UseCases.Building;
using Warehouse.Application.UseCases.FloorNumber;
using Warehouse.Application.UseCases.Item;
using Warehouse.Application.UseCases.ItemCategory;
using Warehouse.Application.UseCases.Place;
using Warehouse.Application.UseCases.PlaceType;
using Warehouse.Application.UseCases.Reports;
using Warehouse.Application.UseCases.StockMovement;
using Warehouse.Application.UseCases.StockMovementType;
using Warehouse.Application.UseCases.Unit;
using Warehouse.Application.UseCases.User;
using Warehouse.Application.UseCases.Warehouse;
using Warehouse.Application.UseCases.Wing;
using Warehouse.Infrastructure.Persistence.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContextFactory<warehouseDbContext>(options =>
{
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection"));
});

builder.Services.AddAutoMapper(cfg => { }, AppDomain.CurrentDomain.GetAssemblies());


builder.Services.AddScoped<IWarehouseRepository, WarehouseRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IWarehouseService, WarehouseService>();

builder.Services.AddScoped<IItemRepository, ItemRepository>();
builder.Services.AddScoped<IStockMovementLineRepository, StockMovementLineRepository>();
builder.Services.AddScoped<IItemService, ItemService>();


builder.Services.AddScoped<IPlaceTypeService, PlaceTypeService>();
builder.Services.AddScoped<IPlaceTypeRepository, PlaceTypeRepository>();

builder.Services.AddScoped<IBuildingRepository, BuildingRepository>();
builder.Services.AddScoped<IBuildingService, BuildingService>();

builder.Services.AddScoped<IFloorNumberRepository, FloorNumberRepository>();
builder.Services.AddScoped<IFloorNumberService, FloorNumberService>();

builder.Services.AddScoped<IWingRepository, WingRepository>();
builder.Services.AddScoped<IWingService, WingService>();

builder.Services.AddScoped<IPlaceRepository, PlaceRepository>();
builder.Services.AddScoped<IPlaceService, PlaceService>();


builder.Services.AddScoped<IPasswordHasher, PasswordHasher>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserService, UserService>();



builder.Services.AddScoped<CreateItemUseCase>();
builder.Services.AddScoped<UpdateItemUseCase>();
builder.Services.AddScoped<DeleteItemUseCase>();
builder.Services.AddScoped<GetItemByIdUseCase>();
builder.Services.AddScoped<GetItemByCodeUseCase>();
builder.Services.AddScoped<GetAllItemsUseCase>();

builder.Services.AddScoped<CreateWarehouseUseCase>();
builder.Services.AddScoped<UpdateWarehouseUseCase>();
builder.Services.AddScoped<DeleteWarehouseUseCase>();
builder.Services.AddScoped<GetWarehouseByIdUseCase>();
builder.Services.AddScoped<GetWarehouseByCodeUseCase>();
builder.Services.AddScoped<GetAllWarehousesUseCase>();


builder.Services.AddScoped<IItemCategoryRepository, ItemCategoryRepository>();
builder.Services.AddScoped<IItemCategoryService, ItemCategoryService>();
builder.Services.AddScoped<CreateItemCategoryUseCase>();
builder.Services.AddScoped<UpdateItemCategoryUseCase>();
builder.Services.AddScoped<DeleteItemCategoryUseCase>();
builder.Services.AddScoped<GetItemCategoryByIdUseCase>();
builder.Services.AddScoped<GetItemCategoryByCodeUseCase>();
builder.Services.AddScoped<GetAllItemCategoriesUseCase>();


builder.Services.AddScoped<IUnitRepository, UnitRepository>();
builder.Services.AddScoped<IUnitService, UnitService>();
builder.Services.AddScoped<CreateUnitUseCase>();
builder.Services.AddScoped<UpdateUnitUseCase>();
builder.Services.AddScoped<DeleteUnitUseCase>();
builder.Services.AddScoped<GetUnitByIdUseCase>();
builder.Services.AddScoped<GetUnitByCodeUseCase>();
builder.Services.AddScoped<GetAllUnitsUseCase>();


builder.Services.AddScoped<IStockMovementTypeRepository, StockMovementTypeRepository>();
builder.Services.AddScoped<IStockMovementTypeService, StockMovementTypeService>();
builder.Services.AddScoped<CreateStockMovementTypeUseCase>();
builder.Services.AddScoped<UpdateStockMovementTypeUseCase>();
builder.Services.AddScoped<DeleteStockMovementTypeUseCase>();
builder.Services.AddScoped<GetStockMovementTypeByIdUseCase>();
builder.Services.AddScoped<GetStockMovementTypeByCodeUseCase>();
builder.Services.AddScoped<GetAllStockMovementTypesUseCase>();
builder.Services.AddScoped<GetStockMovementTypesByDirectionUseCase>();


builder.Services.AddScoped<IStockMovementRepository, StockMovementRepository>();
builder.Services.AddScoped<IStockMovementService, StockMovementService>();
builder.Services.AddScoped<CreateStockMovementUseCase>();
builder.Services.AddScoped<UpdateStockMovementUseCase>();
builder.Services.AddScoped<DeleteStockMovementUseCase>();
builder.Services.AddScoped<GetStockMovementByIdUseCase>();
builder.Services.AddScoped<Warehouse.Application.Contracts.StockMovement.GetStockMovementByMovementNoUseCase>();
builder.Services.AddScoped<Warehouse.Application.Contracts.StockMovement.GetAllStockMovementsUseCase>();
builder.Services.AddScoped<Warehouse.Application.UseCases.StockMovement.PostStockMovementUseCase>();
//builder.Services.AddScoped<UnpostStockMovementUseCase>();
builder.Services.AddScoped<IStockMovementService, StockMovementService>();

// ????? Use Cases ????????
builder.Services.AddScoped<GetMovementReportUseCase>();
builder.Services.AddScoped<GetTopItemsReportUseCase>();
builder.Services.AddScoped<GetLowStockReportUseCase>();



builder.Services.AddScoped<CreatePlaceTypeUseCase>();
builder.Services.AddScoped<GetAllPlaceTypesUseCase>();
builder.Services.AddScoped<GetPlaceTypeByIdUseCase>();
builder.Services.AddScoped<UpdatePlaceTypeUseCase>();
builder.Services.AddScoped<DeletePlaceTypeUseCase>();


builder.Services.AddScoped<CreateBuildingUseCase>();
builder.Services.AddScoped<GetAllBuildingsUseCase>();
builder.Services.AddScoped<GetBuildingByIdUseCase>();
builder.Services.AddScoped<UpdateBuildingUseCase>();
builder.Services.AddScoped<DeleteBuildingUseCase>();

builder.Services.AddScoped<CreateFloorNumberUseCase>();
builder.Services.AddScoped<GetAllFloorNumbersUseCase>();
builder.Services.AddScoped<GetFloorNumberByIdUseCase>();
builder.Services.AddScoped<UpdateFloorNumberUseCase>();
builder.Services.AddScoped<DeleteFloorNumberUseCase>();


builder.Services.AddScoped<CreateWingUseCase>();
builder.Services.AddScoped<GetAllWingsUseCase>();
builder.Services.AddScoped<GetWingByIdUseCase>();
builder.Services.AddScoped<UpdateWingUseCase>();
builder.Services.AddScoped<DeleteWingUseCase>();

builder.Services.AddScoped<CreatePlaceUseCase>();
builder.Services.AddScoped<GetAllPlacesUseCase>();
builder.Services.AddScoped<GetPlaceByIdUseCase>();
builder.Services.AddScoped<GetPlaceByCodeUseCase>();
builder.Services.AddScoped<UpdatePlaceUseCase>();
builder.Services.AddScoped<DeletePlaceUseCase>();


builder.Services.AddScoped<CreateUserUseCase>();
builder.Services.AddScoped<LoginUseCase>();
builder.Services.AddScoped<ChangePasswordUseCase>();
builder.Services.AddScoped<GetAllUsersUseCase>();
builder.Services.AddScoped<GetUserByIdUseCase>();
builder.Services.AddScoped<UpdateUserUseCase>();
builder.Services.AddScoped<DeleteUserUseCase>();

// Add MudBlazor services with Arabic localization
builder.Services.AddMudServices(config =>
{
    config.SnackbarConfiguration.PositionClass = "mud-snackbar-bottom-left";
    config.SnackbarConfiguration.PreventDuplicates = true;
    config.SnackbarConfiguration.MaxDisplayedSnackbars = 5;
    config.SnackbarConfiguration.VisibleStateDuration = 5000;
});

// Add Localization
builder.Services.AddLocalization();

builder.Services.AddAuthorizationCore();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<AuthenticationStateProvider, CustomAuthStateProvider>();

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<AuthService>();

builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = "Cookies";
    options.DefaultChallengeScheme = "Cookies";
})
.AddCookie("Cookies", options =>
{
    options.LoginPath = "/login";
    options.AccessDeniedPath = "/login";
});
builder.Services.AddAuthorization();

// Add services to the container.
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddCascadingAuthenticationState();

var app = builder.Build();

// Ensure database is created with all tables
using (var scope = app.Services.CreateScope())
{
    var dbContextFactory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<warehouseDbContext>>();
    using var db = dbContextFactory.CreateDbContext();
    db.Database.EnsureCreated();

    // Seed default admin user if no users exist
    if (!db.Users.Any())
    {
        var hasher = new Microsoft.AspNetCore.Identity.PasswordHasher<object>();
        db.Users.Add(new warehouse.Domain.Entities.User
        {
            FullName = "مدير النظام",
            UserNmame = "admin",
            Password = hasher.HashPassword(null!, "admin123"),
            Email = "admin@warehouse.local",
            Activation = 1,
            CreatedAt = DateTime.Now
        });
        db.SaveChanges();
    }
}

app.UseAuthentication();
app.UseAuthorization();

// Simple endpoint to sign in user and redirect
app.MapGet("/auth/signin", async (
    string userId,
    string username,
    HttpContext context) =>
{
    var claims = new List<Claim>
    {
        new Claim(ClaimTypes.NameIdentifier, userId),
        new Claim(ClaimTypes.Name, username)
    };

    var identity = new ClaimsIdentity(claims, "Cookies");
    var principal = new ClaimsPrincipal(identity);

    await context.SignInAsync("Cookies", principal);

    return Results.Redirect("/");
})
.AllowAnonymous()
.WithName("SignInEndpoint");

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// app.UseHttpsRedirection(); // Disabled for Replit proxy compatibility


app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
