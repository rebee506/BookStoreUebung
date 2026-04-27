using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Models;

[Table("Bestellung")]
public partial class Bestellung
{
    /// <summary>
    /// 
    /// </summary>
    [Key]
    public long Id { get; set; }

    /// <summary>
    /// 
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime Bestelldatum { get; set; }

    /// <summary>
    /// 
    /// </summary>
    public long KundeId { get; set; }

    /// <summary>
    /// 
    /// </summary>
    [StringLength(128)]
    public string Lieferadresse { get; set; } = null!;

    /// <summary>
    /// 
    /// </summary>
    [Column(TypeName = "decimal(10, 2)")]
    public decimal Gesamtsumme { get; set; }

    /// <summary>
    /// 
    /// </summary>
    [InverseProperty("Bestell")]
    public virtual ICollection<Bestelldetail> Bestelldetails { get; set; } = new List<Bestelldetail>();

    /// <summary>
    /// 
    /// </summary>
    [ForeignKey("KundeId")]
    [InverseProperty("Bestellungs")]
    public virtual Kunde Kunde { get; set; } = null!;
}
