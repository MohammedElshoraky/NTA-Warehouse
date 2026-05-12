using System;
using System.Collections.Generic;
using System.Text;

namespace Warehouse.Application.Contracts.StockMovement
{
    public class StockMovementLineDto
    {
        public long Id { get; set; }
        public long StockMovementId { get; set; }
        public int ItemId { get; set; }
        public string ItemCode { get; set; } = null!;
        public string ItemName { get; set; } = null!;
        public decimal Quantity { get; set; }
        public int UnitId { get; set; }
        public string UnitName { get; set; } = null!;
        public string? Notes { get; set; }
        public decimal? UnitCost { get; set; }
        public decimal? TotalCost { get; set; }

        public ItemDetails? ItemDetails { get; set; }
        public UnitDetails? UnitDetails { get; set; }
    }
}
