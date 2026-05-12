using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace warehouse.Domain.Entities;

public partial class FloorNumber
{
    [Key]
    public long Id { get; set; }

    public string NameEn { get; set; } = null!;

    public string NameAr { get; set; } = null!;

    public byte Activation { get; set; }

    public DateTime? DeletedAt { get; set; }

    public long UserId { get; set; }

    public DateTime? CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    [InverseProperty("FloorNumber")]
    public virtual ICollection<Place> Places { get; set; } = new List<Place>();
}
