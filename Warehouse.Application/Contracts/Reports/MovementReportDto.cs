namespace Warehouse.Application.Contracts.Reports;

/// <summary>
/// DTO ?????? ???? ???????
/// </summary>
public class MovementReportDto
{
    public int MovementId { get; set; }
    public string MovementNo { get; set; } = null!;
    public string ItemCode { get; set; } = null!;
    public string ItemName { get; set; } = null!;
    public string MovementTypeName { get; set; } = null!;
    public string FromWarehouse { get; set; } = string.Empty;
    public string ToWarehouse { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public DateTime MovementDate { get; set; }
    public string Notes { get; set; } = string.Empty;
    public string UserName { get; set; } = "????";
}

/// <summary>
/// ?????? ????? ?????? ??????
/// </summary>
public class MovementReportFilterDto
{
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public int? ItemId { get; set; }
    public int? WarehouseId { get; set; }
    public int? MovementTypeId { get; set; }
}

/// <summary>
/// ??????? ????????? ?????? ??????
/// </summary>
public class MovementReportResultDto
{
    public List<MovementReportDto> Details { get; set; } = new();
    public int TotalMovements { get; set; }
    public decimal TotalQuantity { get; set; }
    public DateTime ReportDate { get; set; } = DateTime.Now;
    public string ReportTitle { get; set; } = "????? ???? ???????";
}
