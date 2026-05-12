using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Warehouse.Application.Contracts.StockMovement
{
    public class CreateStockMovementRequest
    {
        [Required]
        public string MovementNo { get; set; } = null!;

        [Required]
        public int MovementTypeId { get; set; }

        public int? FromWarehouseId { get; set; }

        public int? ToWarehouseId { get; set; }

        [Required]
        public DateTime MovementDate { get; set; }

        public string? ReferenceNo { get; set; }

        public string? Notes { get; set; }

        [Required]
        public int CreatedBy { get; set; }

        public DateTime? CreatedAt { get; set; }

        public bool IsPosted { get; set; } = false;

        [Required]
        public List<StockMovementLineRequest> Lines { get; set; } = new List<StockMovementLineRequest>();
    }
}
