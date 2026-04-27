using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Models;

public partial class Bestelldetail
{
    /// <summary>
    /// 
    /// </summary>
    [Key]
    public long Id { get; set; }

    /// <summary>
    /// 
    /// </summary>
    public long BestellId { get; set; }

    /// <summary>
    /// 
    /// </summary>
    public long ProduktId { get; set; }

    /// <summary>
    /// 
    /// </summary>
    public int Menge { get; set; }

    /// <summary>
    /// 10 Stellen, davon 2 nachkommastellen
    /// </summary>
    [Column(TypeName = "decimal(10, 2)")]
    public decimal Preis { get; set; }

    /// <summary>
    /// BestelleID FK, 
    /// InverseProperty verbindet Bzh zur Liste Bestelldetails in Bestellung
    /// null! EF lädt wert aus der db und Compiler-Warnung wird unterdrückt 
    /// </summary>
    [ForeignKey("BestellId")]
    [InverseProperty("Bestelldetails")]
    public virtual Bestellung Bestell { get; set; } = null!;

    /// <summary>
    /// 
    /// </summary>
    [ForeignKey("ProduktId")]
    [InverseProperty("Bestelldetails")]
    public virtual Produkt Produkt { get; set; } = null!;
}
