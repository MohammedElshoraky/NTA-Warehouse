using System;
using System.Collections.Generic;
using System.Text;

namespace Warehouse.Application.Contracts.StockMovementType
{
    public class CreateStockMovementTypeRequest
    {
        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;
        public byte Direction { get; set; }
        public DateTime? CreatedAt { get; set; }
    }
}
