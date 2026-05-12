using System;
using System.Collections.Generic;
using System.Text;

namespace Warehouse.Application.Contracts.Unit
{
    public class UnitDto
    {
        public int Id { get; set; }
        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;
        public int ItemsCount { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
