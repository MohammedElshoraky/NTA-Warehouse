using System;
using System.Collections.Generic;
using System.Text;

namespace Warehouse.Application.Contracts.ItemCategory
{
    public class CreateItemCategoryRequest
    {
        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;
        public bool IsActive { get; set; }
        public string? Notes { get; set; }
        public DateTime? CreatedAt { get; set; }
    }
}
