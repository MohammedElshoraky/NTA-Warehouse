using System;
using System.Collections.Generic;
using System.Text;

namespace Warehouse.Application.Contracts.Place
{
    public class UpdatePlaceRequest
    {
        public long Id { get; set; }
        public long? BuildingId { get; set; }
        public long? PlaceTypeId { get; set; }
        public long? FloorNumberId { get; set; }
        public long? WingId { get; set; }
        public string? Code { get; set; }
        public string? Description { get; set; }
        public byte? Activation { get; set; }
        public long? UserId { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
