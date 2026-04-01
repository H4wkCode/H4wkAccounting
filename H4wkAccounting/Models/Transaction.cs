using System;
using System.ComponentModel.DataAnnotations;

namespace H4wkAccounting.Models;

public enum TransactionType
{
    Gelir = 0,
    Gider = 1
}

public class Transaction
{
    [Key]
    public int Id { get; set; }

    [Required]
    public DateTime Tarih { get; set; } = DateTime.Today;

    [Required]
    public TransactionType Tur { get; set; }

    [Required]
    [MaxLength(200)]
    public string Aciklama { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Kategori { get; set; } = string.Empty;

    public decimal Tutar { get; set; }

    [MaxLength(500)]
    public string? Not { get; set; }

    public DateTime KayitTarihi { get; set; } = DateTime.Now;
}
