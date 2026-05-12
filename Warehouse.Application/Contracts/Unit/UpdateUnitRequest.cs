using System;
using System.Collections.Generic;
using System.Text;

namespace Warehouse.Application.Contracts.Unit
{
    public class UpdateUnitRequest
    {
        public int Id { get; set; }
        public string? Code { get; set; }
        public string? Name { get; set; }
    }
}
