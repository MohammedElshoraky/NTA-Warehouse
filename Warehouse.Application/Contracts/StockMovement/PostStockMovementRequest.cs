using System;
using System.Collections.Generic;
using System.Text;

namespace Warehouse.Application.Contracts.StockMovement
{
    public class PostStockMovementRequest
    {
        public long Id { get; set; }
        public bool IsPosted { get; set; }
    }
}
