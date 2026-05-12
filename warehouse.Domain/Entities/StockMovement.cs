using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace warehouse.Domain.Entities;


public partial class StockMovement
{
    [Key]
    public long Id { get; set; }

    [StringLength(50)]
    public string MovementNo { get; set; } = null!;

    public int MovementTypeId { get; set; }

    public int? FromWarehouseId { get; set; }

    public int? ToWarehouseId { get; set; }

    public DateTime MovementDate { get; set; }

    [StringLength(100)]
    public string? ReferenceNo { get; set; }

    [StringLength(500)]
    public string? Notes { get; set; }

    public int CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

    public bool IsPosted { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? UpdatedAt { get; set; }

    [Column("USerID")]
    public int? UserId { get; set; }

    public int? IsDeleted { get; set; }

    [ForeignKey("FromWarehouseId")]
    [InverseProperty("StockMovementFromWarehouses")]
    public virtual WarehouseEntity? FromWarehouse { get; set; }

    [ForeignKey("MovementTypeId")]
    [InverseProperty("StockMovements")]
    public virtual StockMovementType MovementType { get; set; } = null!;

    [InverseProperty("StockMovement")]
    public virtual ICollection<StockMovementLine> StockMovementLines { get; set; } = new List<StockMovementLine>();

    [ForeignKey("ToWarehouseId")]
    [InverseProperty("StockMovementToWarehouses")]
    public virtual WarehouseEntity? ToWarehouse { get; set; }
}
