using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PurchasingSystem.Entities;

public class Province
{

    [Key]
    [Column("ProvinceID")]
    [StringLength(2)]
    public string ProvinceId { get; set; } = null!;

    [StringLength(50)]
    public string Description { get; set; } = null!;

    public bool RemoveFromViewFlag { get; set; }

    [InverseProperty("Province")]
    public virtual ICollection<Vendor> Vendors { get; set; } = new List<Vendor>();
}
