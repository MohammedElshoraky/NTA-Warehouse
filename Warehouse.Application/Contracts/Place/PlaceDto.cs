using System;
using System.Collections.Generic;
using System.Text;
using Warehouse.Application.Contracts.Building;
using Warehouse.Application.Contracts.FloorNumber;
using Warehouse.Application.Contracts.PlaceType;
using Warehouse.Application.Contracts.Wing;

namespace Warehouse.Application.Contracts.Place
{
    public class PlaceDto
    {
        public long Id { get; set; }
        public long BuildingId { get; set; }
        public long PlaceTypeId { get; set; }
        public long FloorNumberId { get; set; }
        public long WingId { get; set; }
        public string Code { get; set; } = null!;
        public string Description { get; set; } = null!;
        public byte Activation { get; set; }
        public DateTime? DeletedAt { get; set; }
        public long UserId { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        // Navigation properties for includes
        public BuildingDto? Building { get; set; }
        public PlaceTypeDto? PlaceType { get; set; }
        public FloorNumberDto? FloorNumber { get; set; }
        public WingDto? Wing { get; set; }
    }
}
