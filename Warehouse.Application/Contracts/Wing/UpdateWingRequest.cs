using System;
using System.Collections.Generic;
using System.Text;

namespace Warehouse.Application.Contracts.Wing
{
    public class UpdateWingRequest
    {
        public long Id { get; set; }
        public string? NameEn { get; set; }
        public string? NameAr { get; set; }
        public byte? Activation { get; set; }
        public long? UserId { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
