using System;
using System.Collections.Generic;
using System.Text;

namespace Warehouse.Application.Contracts.Place
{
    public class CreatePlaceRequest
    {
        public long BuildingId { get; set; }
        public long PlaceTypeId { get; set; }
        public long FloorNumberId { get; set; }
        public long WingId { get; set; }
        public string Code { get; set; } = null!;
        public string Description { get; set; } = null!;
        public byte Activation { get; set; }
        public long UserId { get; set; }
        public DateTime? CreatedAt { get; set; }
    }
}
