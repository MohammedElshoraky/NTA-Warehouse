using System;
using System.Collections.Generic;
using System.Text;

namespace Warehouse.Application.Contracts.StockMovement
{
    public class UpdateStockMovementRequest
    {
        public long Id { get; set; }
        public string? MovementNo { get; set; }
        public int? MovementTypeId { get; set; }
        public int? FromWarehouseId { get; set; }
        public int? ToWarehouseId { get; set; }
        public DateTime? MovementDate { get; set; }
        public string? ReferenceNo { get; set; }
        public string? Notes { get; set; }
        public bool? IsPosted { get; set; }
        public List<StockMovementLineRequest>? Lines { get; set; }
    }
}
