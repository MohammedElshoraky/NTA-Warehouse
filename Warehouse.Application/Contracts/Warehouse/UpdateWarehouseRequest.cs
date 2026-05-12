using System;
using System.Collections.Generic;
using System.Text;

namespace Warehouse.Application.Contracts.Warehouse
{
    public class UpdateWarehouseRequest
    {
        public int Id { get; set; }
        public string? Code { get; set; }
        public string? Name { get; set; }
        public string? Location { get; set; }
        public string? Description { get; set; }
        public bool? IsActive { get; set; }
    }
}
