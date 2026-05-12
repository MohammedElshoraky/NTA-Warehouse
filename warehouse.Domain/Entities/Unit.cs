using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Xml.Linq;


namespace warehouse.Domain.Entities;




public partial class Unit
{
    [Key]
    public int Id { get; set; }

    [StringLength(20)]
    public string Code { get; set; } = null!;

    [StringLength(100)]
    public string Name { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime? CreatedAt { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? UpdatedAt { get; set; }

    [Column("USerID")]
    public int? UserId { get; set; }

    public int? IsDeleted { get; set; }

    [InverseProperty("Unit")]
    public virtual ICollection<Item> Items { get; set; } = new List<Item>();

    [InverseProperty("Unit")]
    public virtual ICollection<StockMovementLine> StockMovementLines { get; set; } = new List<StockMovementLine>();
}
