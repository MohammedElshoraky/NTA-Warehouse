using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace warehouse.Domain.Entities;


public partial class Item
{
    [Key]
    public int Id { get; set; }

    [StringLength(50)]
    public string Code { get; set; } = null!;

    [StringLength(200)]
    public string Name { get; set; } = null!;

    public int CategoryId { get; set; }

    [StringLength(100)]
    public string? Barcode { get; set; }

    public int UnitId { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal MinQuantity { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? MaxQuantity { get; set; }

    public bool IsSerialized { get; set; }

    public bool IsActive { get; set; }

    [StringLength(500)]
    public string? Notes { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime CreatedAt { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? UpdatedAt { get; set; }

    [Column("USerID")]
    public int? UserId { get; set; }

    public int? IsDeleted { get; set; }

    [ForeignKey("CategoryId")]
    [InverseProperty("Items")]
    public virtual ItemCategory Category { get; set; } = null!;

    [InverseProperty("Item")]
    public virtual ICollection<StockMovementLine> StockMovementLines { get; set; } = new List<StockMovementLine>();

    [ForeignKey("UnitId")]
    [InverseProperty("Items")]
    public virtual Unit Unit { get; set; } = null!;
}
