using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Models;

[Table("Produkt_Typ")]
public partial class ProduktTyp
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
    [InverseProperty("Typ")]
    public virtual ICollection<Produkt> Produkts { get; set; } = new List<Produkt>();
}
