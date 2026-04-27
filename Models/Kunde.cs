using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Models;

[Table("Kunde")]
[Index("Benutzername", Name = "UQ_Benutzername", IsUnique = true)]
[Index("Email", Name = "UQ_Email", IsUnique = true)]
public partial class Kunde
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
    public string Benutzername { get; set; } = null!;

    /// <summary>
    /// 
    /// </summary>
    [StringLength(64)]
    public string PasswordHash { get; set; } = null!;

    /// <summary>
    /// 
    /// </summary>
    public bool IstAdmin { get; set; }

    /// <summary>
    /// 
    /// </summary>
    [StringLength(64)]
    public string Email { get; set; } = null!;

    /// <summary>
    /// 
    /// </summary>
    [StringLength(128)]
    public string Addresse { get; set; } = null!;

    /// <summary>
    /// 
    /// </summary>
    [StringLength(64)]
    public string? Telefonnummer { get; set; }

    /// <summary>
    /// 
    /// </summary>
    [InverseProperty("Kunde")]
    public virtual ICollection<Bestellung> Bestellungs { get; set; } = new List<Bestellung>();
}
