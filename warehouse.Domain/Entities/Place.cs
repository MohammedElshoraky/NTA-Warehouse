using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace warehouse.Domain.Entities;

public partial class Place
{
    [Key]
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

    [ForeignKey("BuildingId")]
    [InverseProperty("Places")]
    public virtual Building Building { get; set; } = null!;

    [ForeignKey("FloorNumberId")]
    [InverseProperty("Places")]
    public virtual FloorNumber FloorNumber { get; set; } = null!;

    [ForeignKey("PlaceTypeId")]
    [InverseProperty("Places")]
    public virtual PlaceType PlaceType { get; set; } = null!;

    [ForeignKey("WingId")]
    [InverseProperty("Places")]
    public virtual Wing Wing { get; set; } = null!;
}
