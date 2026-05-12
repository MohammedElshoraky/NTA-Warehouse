using Warehouse.Application.Contracts.Reports;
using Warehouse.Application.Contracts.StockMovement;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.Reports;

/// <summary>
/// Use Case ???????? ????? ???? ??????? ???? ???? ?????
/// </summary>
public class GetMovementReportUseCase
{
    private readonly IStockMovementService _stockMovementService;

    public GetMovementReportUseCase(IStockMovementService stockMovementService)
    {
        _stockMovementService = stockMovementService;
    }

    public async Task<MovementReportResultDto> ExecuteAsync(MovementReportFilterDto filter)
    {
        // ?????? ??? ???? ???????? ??? ?????? ??????
        var movements = await _stockMovementService.GetByDateRangeAsync(filter.FromDate, filter.ToDate);

        // ????? ??? ???????? ????????
        var filteredMovements = movements.ToList();

        if (filter.WarehouseId.HasValue)
        {
            filteredMovements = filteredMovements
                .Where(m => m.FromWarehouseId == filter.WarehouseId.Value || m.ToWarehouseId == filter.WarehouseId.Value)
                .ToList();
        }

        if (filter.MovementTypeId.HasValue)
        {
            filteredMovements = filteredMovements
                .Where(m => m.MovementTypeId == filter.MovementTypeId.Value)
                .ToList();
        }

        // ????? ??? DTOs
        var details = filteredMovements
            .SelectMany(m => m.Lines.Select(line => new MovementReportDto
            {
                MovementId = (int)m.Id,
                MovementNo = m.MovementNo,
                ItemCode = line.ItemCode,
                ItemName = line.ItemName,
                MovementTypeName = m.MovementTypeName,
                FromWarehouse = m.FromWarehouseName ?? "-",
                ToWarehouse = m.ToWarehouseName ?? "-",
                Quantity = line.Quantity,
                MovementDate = m.MovementDate,
                Notes = m.Notes ?? string.Empty
            }))
            .OrderByDescending(m => m.MovementDate)
            .ToList();

        return new MovementReportResultDto
        {
            Details = details,
            TotalMovements = filteredMovements.Count,
            TotalQuantity = details.Sum(d => d.Quantity),
            ReportDate = DateTime.Now
        };
    }
}
