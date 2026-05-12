using System;
using System.Collections.Generic;
using System.Text;

namespace Warehouse.Application.Contracts.StockMovement
{
    public class StockMovementFilter
    {
        public int? MovementTypeId { get; set; }
        public int? WarehouseId { get; set; }
        public int? ItemId { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public bool? IsPosted { get; set; }
        public string? ReferenceNo { get; set; }
        public string? MovementNo { get; set; }
    }
}
