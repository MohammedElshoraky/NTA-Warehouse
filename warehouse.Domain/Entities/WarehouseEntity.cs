using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Xml.Linq;

namespace warehouse.Domain.Entities;

[Table("WarehouseEntity")]
public partial class WarehouseEntity
{
    [Key]
    public int Id { get; set; }

    [StringLength(50)]
    public string Code { get; set; } = null!;

    [StringLength(200)]
    public string Name { get; set; } = null!;

    [StringLength(300)]
    public string? Location { get; set; }

    [StringLength(500)]
    public string? Description { get; set; }

    public bool IsActive { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CreatedAt { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? UpdatedAt { get; set; }

    [Column("USerID")]
    public int? UserId { get; set; }

    public int? IsDeleted { get; set; }

    [InverseProperty("FromWarehouse")]
    public virtual ICollection<StockMovement> StockMovementFromWarehouses { get; set; } = new List<StockMovement>();

    [InverseProperty("ToWarehouse")]
    public virtual ICollection<StockMovement> StockMovementToWarehouses { get; set; } = new List<StockMovement>();
}
