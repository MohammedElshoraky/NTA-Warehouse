using System;
using System.Collections.Generic;
using System.Text;

namespace Warehouse.Application.Contracts.StockMovementType
{
    public class UpdateStockMovementTypeRequest
    {
        public int Id { get; set; }
        public string? Code { get; set; }
        public string? Name { get; set; }
        public byte? Direction { get; set; }
    }
}
