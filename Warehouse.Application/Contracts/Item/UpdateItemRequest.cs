using System;
using System.Collections.Generic;
using System.Text;

namespace Warehouse.Application.Contracts.Item
{
    public class UpdateItemRequest
    {
        public int Id { get; set; }
        public string? Code { get; set; }
        public string? Name { get; set; }
        public int? CategoryId { get; set; }
        public string? Barcode { get; set; }
        public int? UnitId { get; set; }
        public decimal? MinQuantity { get; set; }
        public decimal? MaxQuantity { get; set; }
        public bool? IsSerialized { get; set; }
        public bool? IsActive { get; set; }
        public string? Notes { get; set; }
    }
}
