using System;
using System.Collections.Generic;
using System.Text;

namespace Warehouse.Application.Contracts.Unit
{
    public class CreateUnitRequest
    {
        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;
        public DateTime? CreatedAt { get; set; }
    }
}
