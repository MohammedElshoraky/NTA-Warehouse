using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.ItemCategory;
using Warehouse.Application.Contracts.Unit;

namespace Warehouse.Application.Contracts.Item
{
    public class ItemDto
    {
        public int Id { get; set; }
        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;
        public int CategoryId { get; set; }
        public string? Barcode { get; set; }
        public int UnitId { get; set; }
        public decimal MinQuantity { get; set; }
        public decimal? MaxQuantity { get; set; }
        public bool IsSerialized { get; set; }
        public bool IsActive { get; set; }
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; }
        public ItemCategoryDto? Category { get; set; }
        public UnitDto? Unit { get; set; }

        public int Sequence { get; set; }
    }
}
