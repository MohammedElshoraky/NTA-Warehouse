using System;
using System.Collections.Generic;
using System.Text;

namespace Warehouse.Application.Contracts.FloorNumber
{
    public class FloorNumberDto
    {
        public long Id { get; set; }
        public string NameEn { get; set; } = null!;
        public string NameAr { get; set; } = null!;
        public byte Activation { get; set; }
        public DateTime? DeletedAt { get; set; }
        public long UserId { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
