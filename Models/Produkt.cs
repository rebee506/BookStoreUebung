using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Models;

[Table("Produkt")]
public partial class Produkt
{
    /// <summary>
    /// 
    /// </summary>
    [Key]
    public long Id { get; set; }

    /// <summary>
    /// 
    /// </summary>
    [StringLength(64)]
    public string Name { get; set; } = null!;

    /// <summary>
    /// 
    /// </summary>
    [Column(TypeName = "decimal(10, 2)")]
    public decimal Preis { get; set; }

    /// <summary>
    /// 
    /// </summary>
    [StringLength(256)]
    public string? Beschreibung { get; set; }

    /// <summary>
    /// 
    /// </summary>
    [StringLength(256)]
    public string? ImgUrl { get; set; }
    
    /// <summary>
    /// 
    /// </summary>
    public long TypId { get; set; }

    /// <summary>
    /// 
    /// </summary>
    [InverseProperty("Produkt")]
    public virtual ICollection<Bestelldetail> Bestelldetails { get; set; } = new List<Bestelldetail>();

    /// <summary>
    /// 
    /// </summary>
    [ForeignKey("TypId")]
    [InverseProperty("Produkts")]
    public virtual ProduktTyp Typ { get; set; } = null!;
}
