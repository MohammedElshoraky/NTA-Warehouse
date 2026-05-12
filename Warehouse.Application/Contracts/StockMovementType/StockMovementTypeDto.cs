using System;
using System.Collections.Generic;
using System.Text;

namespace Warehouse.Application.Contracts.StockMovementType
{
    public class StockMovementTypeDto
    {
        public int Id { get; set; }
        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;
        public byte Direction { get; set; }
        public string DirectionName { get; set; } = null!;
        public int MovementsCount { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
