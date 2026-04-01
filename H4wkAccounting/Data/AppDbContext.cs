using Microsoft.EntityFrameworkCore;
using H4wkAccounting.Models;
using System;
using System.IO;

namespace H4wkAccounting.Data;

public class AppDbContext : DbContext
{
    public DbSet<Transaction> Transactions { get; set; } = null!;

    private static string DbPath
    {
        get
        {
            var appDir = AppDomain.CurrentDomain.BaseDirectory;
            return Path.Combine(appDir, "h4wkmuhasebe.db");
        }
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite($"Data Source={DbPath}");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Transaction>(entity =>
        {
            entity.ToTable("Islemler");
            entity.HasIndex(e => e.Tarih);
            entity.HasIndex(e => e.Tur);
            entity.HasIndex(e => e.Kategori);
            entity.Property(e => e.Tutar).HasColumnType("decimal(18,2)");
        });
    }

    public static void EnsureCreated()
    {
        using var db = new AppDbContext();
        db.Database.EnsureCreated();
    }
}
