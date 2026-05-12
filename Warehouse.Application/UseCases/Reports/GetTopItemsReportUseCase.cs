using Warehouse.Application.Contracts.Reports;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.Reports;

/// <summary>
/// Use Case ???????? ????? ??????? ?????? ????
/// </summary>
public class GetTopItemsReportUseCase
{
    private readonly IStockMovementService _stockMovementService;

    public GetTopItemsReportUseCase(IStockMovementService stockMovementService)
    {
        _stockMovementService = stockMovementService;
    }

    public async Task<TopItemsReportResultDto> ExecuteAsync(int topCount = 10, int days = 30)
    {
        var fromDate = DateTime.Now.AddDays(-days).Date;
        var toDate = DateTime.Now.Date;

        // ?????? ??? ???? ???????? ???? ??????
        var movements = await _stockMovementService.GetByDateRangeAsync(fromDate, toDate);

        // ????? ???????? ??? ????? ?? Lines
        var topItems = movements
            .SelectMany(m => m.Lines.Select(l => new { l.ItemId, l.ItemCode, l.ItemName, l.Quantity, m.MovementDate }))
            .GroupBy(l => new { l.ItemId, l.ItemCode, l.ItemName })
            .Select(g => new
            {
                ItemId = g.Key.ItemId,
                ItemCode = g.Key.ItemCode,
                ItemName = g.Key.ItemName,
                MovementsCount = g.Count(),
                TotalQuantity = g.Sum(x => x.Quantity),
                LastMovement = g.Max(x => x.MovementDate)
            })
            .OrderByDescending(g => g.MovementsCount)
            .Take(topCount)
            .ToList();

        var totalMovements = movements.Sum(m => m.Lines.Count);

        var items = topItems
            .Select(t => new TopItemsReportDto
            {
                ItemId = t.ItemId,
                ItemCode = t.ItemCode,
                ItemName = t.ItemName,
                CategoryName = "???? ???",
                MovementsCount = t.MovementsCount,
                TotalQuantityMoved = t.TotalQuantity,
                LastMovement = t.LastMovement,
                CurrentStock = 0,
                Percentage = totalMovements > 0 ? (int)((t.MovementsCount * 100) / totalMovements) : 0
            })
            .ToList();

        return new TopItemsReportResultDto
        {
            Items = items,
            TotalUniqueItems = topItems.Count,
            TotalMovements = totalMovements,
            TopCount = topCount,
            ReportDate = DateTime.Now
        };
    }
}
