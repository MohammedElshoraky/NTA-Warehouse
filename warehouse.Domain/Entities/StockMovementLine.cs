using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace warehouse.Domain.Entities;

public partial class StockMovementLine
{
    [Key]
    public long Id { get; set; }

    public long StockMovementId { get; set; }

    public int ItemId { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal Quantity { get; set; }

    public int UnitId { get; set; }

    [StringLength(300)]
    public string? Notes { get; set; }

    [Column(TypeName = "decimal(18, 4)")]
    public decimal? UnitCost { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CreatedAt { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? UpdatedAt { get; set; }

    [Column("USerID")]
    public int? UserId { get; set; }

    public int? IsDeleted { get; set; }

    [ForeignKey("ItemId")]
    [InverseProperty("StockMovementLines")]
    public virtual Item Item { get; set; } = null!;

    [ForeignKey("StockMovementId")]
    [InverseProperty("StockMovementLines")]
    public virtual StockMovement StockMovement { get; set; } = null!;

    [ForeignKey("UnitId")]
    [InverseProperty("StockMovementLines")]
    public virtual Unit Unit { get; set; } = null!;
}
