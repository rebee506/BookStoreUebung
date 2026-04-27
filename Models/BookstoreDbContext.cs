using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Models;

public partial class BookstoreDbContext : DbContext
{
    public BookstoreDbContext()
    {
    }

    public BookstoreDbContext(DbContextOptions<BookstoreDbContext> options) : base(options)
    {
    }

    public virtual DbSet<Bestelldetail> Bestelldetails { get; set; }

    public virtual DbSet<Bestellung> Bestellungs { get; set; }

    public virtual DbSet<Kunde> Kundes { get; set; }

    public virtual DbSet<Produkt> Produkts { get; set; }

    public virtual DbSet<ProduktTyp> ProduktTyps { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Bestelldetail>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Bestelld__3214EC07BA14EF00"); //3214EC07E4E2DA09 ist ein automatisch generierter SQL Server Name

            entity.HasOne(d => d.Bestell).WithMany(p => p.Bestelldetails)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Bestelldetails_Order");

            entity.HasOne(d => d.Produkt).WithMany(p => p.Bestelldetails)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Bestelldetails_Produkt");
        });

        modelBuilder.Entity<Bestellung>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Bestellu__3214EC07E4E2DA09");

            entity.Property(e => e.Bestelldatum).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Kunde).WithMany(p => p.Bestellungs)        //Bestellung has one Kunde, Kunde can have many Bestellungen...
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Bestellung");
        });

        modelBuilder.Entity<Kunde>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Kunde__3214EC07A45B015A");
        });

        modelBuilder.Entity<Produkt>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Produkt__3214EC07DE5DE9E1");

            entity.HasOne(d => d.Typ).WithMany(p => p.Produkts)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Produkt_PT");
        });

        modelBuilder.Entity<ProduktTyp>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Produkt___3214EC073A1F251D");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
