using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Warehouse.Application.Contracts.StockMovement
{
    public class StockMovementLineRequest
    {
        [Required]
        public int ItemId { get; set; }

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal Quantity { get; set; }

        [Required]
        public int UnitId { get; set; }

        public string? Notes { get; set; }

        [Range(0, double.MaxValue)]
        public decimal? UnitCost { get; set; }
    }
}
