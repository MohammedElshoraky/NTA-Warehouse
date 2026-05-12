using System;
using System.Collections.Generic;
using System.Text;

namespace Warehouse.Application.Contracts.StockMovement
{
    public class StockMovementDetailsDto : StockMovementDto
    {
        public WarehouseDetails? FromWarehouseDetails { get; set; }
        public WarehouseDetails? ToWarehouseDetails { get; set; }
        public MovementTypeDetails? MovementTypeDetails { get; set; }
        public UserDetails? CreatedByUser { get; set; }
        public bool IsPostable { get; set; }
        public bool IsUnpostable { get; set; }
        public DateTime? LastModifiedAt { get; set; }
        public List<StockMovementLineDetailsDto> LineDetails { get; set; } = new List<StockMovementLineDetailsDto>();
    }

    public class StockMovementLineDetailsDto : StockMovementLineDto
    {
        public ItemDetails? ItemDetails { get; set; }
        public UnitDetails? UnitDetails { get; set; }
    }

    public class StockMovementSummaryDto
    {
        public long Id { get; set; }
        public string MovementNo { get; set; } = null!;
        public string MovementTypeName { get; set; } = null!;
        public DateTime MovementDate { get; set; }
        public string? FromWarehouseName { get; set; }
        public string? ToWarehouseName { get; set; }
        public string? ReferenceNo { get; set; }
        public bool IsPosted { get; set; }
        public DateTime CreatedAt { get; set; }
        public int TotalLines { get; set; }
        public decimal TotalQuantity { get; set; }
        public decimal TotalCost { get; set; }
        public int ItemsCount { get; set; }
    }

    public class WarehouseDetails
    {
        public int Id { get; set; }
        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string? Location { get; set; }
        public bool IsActive { get; set; }
    }

    public class MovementTypeDetails
    {
        public int Id { get; set; }
        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;
        public byte Direction { get; set; }
        public string DirectionName { get; set; } = null!;
    }

    public class ItemDetails
    {
        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string? Barcode { get; set; }
        public int CategoryId { get; set; }
        public string? CategoryName { get; set; }
        public bool IsSerialized { get; set; }
        public bool IsActive { get; set; }
    }

    public class UnitDetails
    {
        public int Id { get; set; }
        public string Code { get; set; } = null!;
        public string Name { get; set; } = null!;
    }

    public class UserDetails
    {
        public int Id { get; set; }
        public string? Username { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }
    }

}
