using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using ClosedXML.Excel;
using H4wkAccounting.Data;
using H4wkAccounting.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Win32;

namespace H4wkAccounting.ViewModels;

public class MainViewModel : BaseViewModel
{
    private ObservableCollection<Transaction> _transactions = new();
    private Transaction? _selectedTransaction;
    private string _aciklama = string.Empty;
    private string _kategori = string.Empty;
    private decimal _tutar;
    private DateTime _tarih = DateTime.Today;
    private TransactionType _tur = TransactionType.Gelir;
    private string? _not;
    private string _aramaMetni = string.Empty;
    private DateTime? _baslangicTarihi;
    private DateTime? _bitisTarihi;
    private int _selectedTurFilter = 0; // 0 = Tümü, 1 = Gelir, 2 = Gider
    private decimal _toplamGelir;
    private decimal _toplamGider;
    private decimal _bakiye;
    private bool _isEditing;

    public ObservableCollection<Transaction> Transactions
    {
        get => _transactions;
        set => SetProperty(ref _transactions, value);
    }

    public Transaction? SelectedTransaction
    {
        get => _selectedTransaction;
        set
        {
            if (SetProperty(ref _selectedTransaction, value) && value != null && !_isEditing)
            {
                LoadTransactionToForm(value);
            }
        }
    }

    public string Aciklama { get => _aciklama; set => SetProperty(ref _aciklama, value); }
    public string Kategori { get => _kategori; set => SetProperty(ref _kategori, value); }
    public decimal Tutar { get => _tutar; set => SetProperty(ref _tutar, value); }
    public DateTime Tarih { get => _tarih; set => SetProperty(ref _tarih, value); }
    public TransactionType Tur { get => _tur; set => SetProperty(ref _tur, value); }
    public string? Not { get => _not; set => SetProperty(ref _not, value); }
    public string AramaMetni { get => _aramaMetni; set => SetProperty(ref _aramaMetni, value); }
    public DateTime? BaslangicTarihi { get => _baslangicTarihi; set => SetProperty(ref _baslangicTarihi, value); }
    public DateTime? BitisTarihi { get => _bitisTarihi; set => SetProperty(ref _bitisTarihi, value); }
    public int SelectedTurFilter { get => _selectedTurFilter; set => SetProperty(ref _selectedTurFilter, value); }
    public decimal ToplamGelir { get => _toplamGelir; set => SetProperty(ref _toplamGelir, value); }
    public decimal ToplamGider { get => _toplamGider; set => SetProperty(ref _toplamGider, value); }
    public decimal Bakiye { get => _bakiye; set => SetProperty(ref _bakiye, value); }
    public bool IsEditing { get => _isEditing; set => SetProperty(ref _isEditing, value); }

    public ObservableCollection<string> Kategoriler { get; } = new()
    {
        "Satış",
        "Hizmet",
        "Kira",
        "Fatura",
        "Maaş",
        "Malzeme",
        "Ulaşım",
        "Yemek",
        "Vergi",
        "Sigorta",
        "Diğer"
    };

    public ICommand KaydetCommand { get; }
    public ICommand SilCommand { get; }
    public ICommand TemizleCommand { get; }
    public ICommand AraCommand { get; }
    public ICommand FiltreTemizleCommand { get; }
    public ICommand GuncelleCommand { get; }
    public ICommand ExcelAktarCommand { get; }

    public MainViewModel()
    {
        KaydetCommand = new RelayCommand(_ => Kaydet());
        SilCommand = new RelayCommand(_ => Sil(), _ => SelectedTransaction != null);
        TemizleCommand = new RelayCommand(_ => FormuTemizle());
        AraCommand = new RelayCommand(_ => Ara());
        FiltreTemizleCommand = new RelayCommand(_ => FiltreTemizle());
        GuncelleCommand = new RelayCommand(_ => Guncelle(), _ => SelectedTransaction != null);
        ExcelAktarCommand = new RelayCommand(_ => ExceleAktar(), _ => Transactions.Count > 0);

        VerileriYukle();
    }

    private void VerileriYukle()
    {
        using var db = new AppDbContext();
        var list = db.Transactions.OrderByDescending(t => t.Tarih).ThenByDescending(t => t.Id).ToList();
        Transactions = new ObservableCollection<Transaction>(list);
        ToplamHesapla();
    }

    private void ToplamHesapla()
    {
        ToplamGelir = Transactions.Where(t => t.Tur == TransactionType.Gelir).Sum(t => t.Tutar);
        ToplamGider = Transactions.Where(t => t.Tur == TransactionType.Gider).Sum(t => t.Tutar);
        Bakiye = ToplamGelir - ToplamGider;
    }

    private void Kaydet()
    {
        if (string.IsNullOrWhiteSpace(Aciklama))
        {
            MessageBox.Show("Açıklama boş olamaz!", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        if (Tutar <= 0)
        {
            MessageBox.Show("Tutar 0'dan büyük olmalıdır!", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        if (string.IsNullOrWhiteSpace(Kategori))
        {
            MessageBox.Show("Kategori seçiniz!", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var transaction = new Transaction
        {
            Tarih = Tarih,
            Tur = Tur,
            Aciklama = Aciklama.Trim(),
            Kategori = Kategori.Trim(),
            Tutar = Tutar,
            Not = Not?.Trim(),
            KayitTarihi = DateTime.Now
        };

        using var db = new AppDbContext();
        db.Transactions.Add(transaction);
        db.SaveChanges();

        FormuTemizle();
        VerileriYukle();
    }

    private void Guncelle()
    {
        if (SelectedTransaction == null) return;

        if (string.IsNullOrWhiteSpace(Aciklama) || Tutar <= 0 || string.IsNullOrWhiteSpace(Kategori))
        {
            MessageBox.Show("Tüm alanları doldurunuz!", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var result = MessageBox.Show("Kaydı güncellemek istediğinize emin misiniz?", "Onay",
            MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (result != MessageBoxResult.Yes) return;

        _isEditing = true;
        using var db = new AppDbContext();
        var entity = db.Transactions.Find(SelectedTransaction.Id);
        if (entity != null)
        {
            entity.Tarih = Tarih;
            entity.Tur = Tur;
            entity.Aciklama = Aciklama.Trim();
            entity.Kategori = Kategori.Trim();
            entity.Tutar = Tutar;
            entity.Not = Not?.Trim();
            db.SaveChanges();
        }
        _isEditing = false;

        FormuTemizle();
        VerileriYukle();
    }

    private void Sil()
    {
        if (SelectedTransaction == null) return;

        var result = MessageBox.Show("Bu kaydı silmek istediğinize emin misiniz?", "Silme Onayı",
            MessageBoxButton.YesNo, MessageBoxImage.Warning);
        if (result != MessageBoxResult.Yes) return;

        using var db = new AppDbContext();
        var entity = db.Transactions.Find(SelectedTransaction.Id);
        if (entity != null)
        {
            db.Transactions.Remove(entity);
            db.SaveChanges();
        }

        FormuTemizle();
        VerileriYukle();
    }

    private void FormuTemizle()
    {
        Aciklama = string.Empty;
        Kategori = string.Empty;
        Tutar = 0;
        Tarih = DateTime.Today;
        Tur = TransactionType.Gelir;
        Not = null;
        SelectedTransaction = null;
    }

    private void Ara()
    {
        using var db = new AppDbContext();
        IQueryable<Transaction> query = db.Transactions;

        if (!string.IsNullOrWhiteSpace(AramaMetni))
        {
            var search = AramaMetni.Trim().ToLower();
            query = query.Where(t =>
                t.Aciklama.ToLower().Contains(search) ||
                t.Kategori.ToLower().Contains(search) ||
                (t.Not != null && t.Not.ToLower().Contains(search)));
        }

        if (BaslangicTarihi.HasValue)
            query = query.Where(t => t.Tarih >= BaslangicTarihi.Value);

        if (BitisTarihi.HasValue)
            query = query.Where(t => t.Tarih <= BitisTarihi.Value);

        if (SelectedTurFilter > 0)
            query = query.Where(t => t.Tur == (TransactionType)(SelectedTurFilter - 1));

        var list = query.OrderByDescending(t => t.Tarih).ThenByDescending(t => t.Id).ToList();
        Transactions = new ObservableCollection<Transaction>(list);
        ToplamHesapla();
    }

    private void FiltreTemizle()
    {
        AramaMetni = string.Empty;
        BaslangicTarihi = null;
        BitisTarihi = null;
        SelectedTurFilter = 0;
        VerileriYukle();
    }

    private void LoadTransactionToForm(Transaction t)
    {
        Aciklama = t.Aciklama;
        Kategori = t.Kategori;
        Tutar = t.Tutar;
        Tarih = t.Tarih;
        Tur = t.Tur;
        Not = t.Not;
    }

    private void ExceleAktar()
    {
        if (Transactions.Count == 0)
        {
            MessageBox.Show("Aktarılacak kayıt bulunamadı!", "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var dialog = new SaveFileDialog
        {
            Filter = "Excel Dosyası (*.xlsx)|*.xlsx",
            FileName = $"H4wk_Muhasebe_{DateTime.Now:yyyy-MM-dd}",
            Title = "Excel Dosyasını Kaydet"
        };

        if (dialog.ShowDialog() != true) return;

        try
        {
            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add("Gelir Gider");

            // Başlıklar
            ws.Cell(1, 1).Value = "Tarih";
            ws.Cell(1, 2).Value = "Tür";
            ws.Cell(1, 3).Value = "Kategori";
            ws.Cell(1, 4).Value = "Açıklama";
            ws.Cell(1, 5).Value = "Tutar (₺)";
            ws.Cell(1, 6).Value = "Not";

            var headerRange = ws.Range(1, 1, 1, 6);
            headerRange.Style.Font.Bold = true;
            headerRange.Style.Fill.BackgroundColor = XLColor.FromHtml("#1E293B");
            headerRange.Style.Font.FontColor = XLColor.White;
            headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            // Veriler
            for (int i = 0; i < Transactions.Count; i++)
            {
                var t = Transactions[i];
                int row = i + 2;
                ws.Cell(row, 1).Value = t.Tarih.ToString("dd.MM.yyyy");
                ws.Cell(row, 2).Value = t.Tur == TransactionType.Gelir ? "Gelir" : "Gider";
                ws.Cell(row, 3).Value = t.Kategori;
                ws.Cell(row, 4).Value = t.Aciklama;
                ws.Cell(row, 5).Value = t.Tutar;
                ws.Cell(row, 6).Value = t.Not ?? "";

                // Gelir yeşil, gider kırmızı
                var rowRange = ws.Range(row, 1, row, 6);
                if (t.Tur == TransactionType.Gelir)
                    rowRange.Style.Font.FontColor = XLColor.FromHtml("#16A34A");
                else
                    rowRange.Style.Font.FontColor = XLColor.FromHtml("#DC2626");
            }

            // Özet satırları
            int summaryRow = Transactions.Count + 3;
            var gelirToplam = Transactions.Where(t => t.Tur == TransactionType.Gelir).Sum(t => t.Tutar);
            var giderToplam = Transactions.Where(t => t.Tur == TransactionType.Gider).Sum(t => t.Tutar);

            ws.Cell(summaryRow, 4).Value = "TOPLAM GELİR:";
            ws.Cell(summaryRow, 5).Value = gelirToplam;
            ws.Cell(summaryRow, 4).Style.Font.Bold = true;
            ws.Cell(summaryRow, 5).Style.Font.Bold = true;
            ws.Cell(summaryRow, 5).Style.Font.FontColor = XLColor.FromHtml("#16A34A");

            ws.Cell(summaryRow + 1, 4).Value = "TOPLAM GİDER:";
            ws.Cell(summaryRow + 1, 5).Value = giderToplam;
            ws.Cell(summaryRow + 1, 4).Style.Font.Bold = true;
            ws.Cell(summaryRow + 1, 5).Style.Font.Bold = true;
            ws.Cell(summaryRow + 1, 5).Style.Font.FontColor = XLColor.FromHtml("#DC2626");

            ws.Cell(summaryRow + 2, 4).Value = "BAKİYE:";
            ws.Cell(summaryRow + 2, 5).Value = gelirToplam - giderToplam;
            ws.Cell(summaryRow + 2, 4).Style.Font.Bold = true;
            ws.Cell(summaryRow + 2, 5).Style.Font.Bold = true;

            // Tutar formatı
            ws.Column(5).Style.NumberFormat.Format = "#,##0.00";

            // Sütun genişliklerini otomatik ayarla
            ws.Columns().AdjustToContents();

            workbook.SaveAs(dialog.FileName);

            MessageBox.Show($"{Transactions.Count} kayıt başarıyla Excel'e aktarıldı!", "Başarılı",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Excel dosyası oluşturulurken hata oluştu:\n{ex.Message}", "Hata",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
