using System;
using System.Collections.Generic;
using System.Text;

namespace Warehouse.Application.Contracts.Warehouse
{
    public class WarehouseDto
    {
        public int Id { get; set; }
        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string? Location { get; set; }
        public string? Description { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
