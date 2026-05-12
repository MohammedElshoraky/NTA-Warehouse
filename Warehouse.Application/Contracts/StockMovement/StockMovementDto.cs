using System;
using System.Collections.Generic;
using System.Text;

namespace Warehouse.Application.Contracts.StockMovement
{
    public class StockMovementDto
    {
        public long Id { get; set; }
        public string MovementNo { get; set; } = null!;
        public int MovementTypeId { get; set; }
        public string MovementTypeName { get; set; } = null!;
        public byte MovementTypeDirection { get; set; }
        public int? FromWarehouseId { get; set; }
        public string? FromWarehouseName { get; set; }
        public int? ToWarehouseId { get; set; }
        public string? ToWarehouseName { get; set; }
        public DateTime MovementDate { get; set; }
        public string? ReferenceNo { get; set; }
        public string? Notes { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsPosted { get; set; }
        public List<StockMovementLineDto> Lines { get; set; } = new List<StockMovementLineDto>();
        public decimal TotalQuantity { get; set; }
        public decimal TotalCost { get; set; }
    }
}
