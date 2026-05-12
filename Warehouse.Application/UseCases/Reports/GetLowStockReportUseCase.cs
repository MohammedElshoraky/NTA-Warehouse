using Warehouse.Application.Contracts.Reports;
using Warehouse.Application.Interfaces;

namespace Warehouse.Application.UseCases.Reports;

/// <summary>
/// Use Case ???????? ????? ??????? ???? ???? ???? ??????
/// </summary>
public class GetLowStockReportUseCase
{
    private readonly IItemService _itemService;

    public GetLowStockReportUseCase(IItemService itemService)
    {
        _itemService = itemService;
    }

    public async Task<LowStockReportResultDto> ExecuteAsync(LowStockFilterDto filter)
    {
        var items = await _itemService.GetActiveItemsAsync();

        var lowStockItems = new List<LowStockReportDto>();
        int criticalCount = 0;
        int warningCount = 0;

        foreach (var item in items)
        {
            // ????? ???????
            if (filter.CategoryId.HasValue && item.CategoryId != filter.CategoryId.Value)
                continue;

            // ?? ???? CurrentQuantity ?? ItemDto? ??????? 0 ????
            var currentQuantity = 0m;
            var minQuantity = item.MinQuantity;

            // ????? ??????
            string status = "????";
            if (currentQuantity < minQuantity)
            {
                status = "???";
                criticalCount++;
            }
            else if (currentQuantity < minQuantity * 1.5m)
            {
                status = "?????";
                warningCount++;
            }
            else
            {
                continue;
            }

            // ??? ?? ????? ???? ?????? ????? ?????
            if (!string.IsNullOrEmpty(filter.Status) && filter.Status != "all" && filter.Status != status.ToLower())
                continue;

            lowStockItems.Add(new LowStockReportDto
            {
                ItemId = item.Id,
                ItemCode = item.Code,
                ItemName = item.Name,
                CategoryName = item.Category?.Name ?? "???? ???",
                CurrentQuantity = currentQuantity,
                MinQuantity = minQuantity,
                MaxQuantity = item.MaxQuantity ?? 0,
                Shortage = Math.Max(0, minQuantity - currentQuantity),
                WarehouseName = "???? ???????",
                Status = status
            });
        }

        return new LowStockReportResultDto
        {
            Items = lowStockItems.OrderBy(i => i.Shortage).ThenBy(i => i.CurrentQuantity).ToList(),
            CriticalItems = criticalCount,
            WarningItems = warningCount,
            TotalAffectedItems = lowStockItems.Count,
            ReportDate = DateTime.Now
        };
    }
}
