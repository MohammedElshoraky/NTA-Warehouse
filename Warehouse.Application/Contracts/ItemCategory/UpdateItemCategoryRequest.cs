using System;
using System.Collections.Generic;
using System.Text;

namespace Warehouse.Application.Contracts.ItemCategory
{
    public class UpdateItemCategoryRequest
    {
        public int Id { get; set; }
        public string? Code { get; set; }
        public string? Name { get; set; }
        public bool? IsActive { get; set; }
        public string? Notes { get; set; }
    }
}
