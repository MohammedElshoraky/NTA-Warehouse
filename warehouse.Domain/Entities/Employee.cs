using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace warehouse.Domain.Entities;

public partial class Employee
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    public string Code { get; set; } = null!;

    [Column("FullNameEN")]
    public string FullNameEn { get; set; } = null!;

    [Column("FullNameAR")]
    public string FullNameAr { get; set; } = null!;

    public string DepartmentNameEn { get; set; } = null!;

    [Column("DepartmentNameAR")]
    public string DepartmentNameAr { get; set; } = null!;
}
