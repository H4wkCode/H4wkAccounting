# H4WK Muhasebe

**Basit Usul Gelir - Gider Takip Programı**

Yaşlı ve bilgisayar kullanımında tecrübesiz kullanıcılar için tasarlanmış, sade ve kolay kullanımlı bir masaüstü muhasebe uygulamasıdır. Kuruluma gerek yoktur — indirin, çalıştırın, hemen kullanmaya başlayın.

---

## Ekran Görüntüsü

![H4WK Muhasebe](docs/screenshot.png)

---

## Özellikler

- **Gelir ve Gider Kaydı** — Tarih, tür, kategori, açıklama ve tutar girerek kolayca kayıt oluşturun
- **Anlık Özet** — Toplam gelir, toplam gider ve bakiye ekranın üstünde her zaman görünür
- **Düzenleme ve Silme** — Listeden bir kaydı seçip güncelleyebilir veya silebilirsiniz
- **Arama ve Filtreleme** — Tarih aralığı, metin araması veya gelir/gider türüne göre filtreleyin
- **Hazır Kategoriler** — Satış, Hizmet, Kira, Fatura, Maaş, Malzeme, Ulaşım, Yemek, Vergi, Sigorta, Diğer
- **Taşınabilir** — Klasörü kopyala-yapıştır ile başka bilgisayara taşıyabilirsiniz, verileriniz de birlikte gelir
- **Türkçe Arayüz** — Tamamen Türkçe, sade ve anlaşılır tasarım

---

## İndirme ve Kurulum

### Hızlı Kurulum (Önerilen)

1. [Releases](../../releases) sayfasına gidin
2. En son sürümdeki **H4wkMuhasebe-win-x64.zip** dosyasını indirin
3. ZIP dosyasını bir klasöre çıkarın
4. **H4wkAccounting.exe** dosyasını çift tıklayarak çalıştırın

> **Not:** Bilgisayarınızda herhangi bir ek program kurmanıza gerek yoktur. Uygulama kendi başına çalışır.

### Geliştirici Kurulumu

Kaynak koddan derlemek isteyenler için:

```bash
git clone https://github.com/FaikTanlworking/H4wkAccounting.git
cd H4wkAccounting
dotnet build
dotnet run --project H4wkAccounting
```

**Gereksinim:** [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

---

## Nasıl Kullanılır?

### Yeni Kayıt Ekleme
1. Sol taraftaki formdan **Tarih**, **Tür** (Gelir/Gider), **Kategori**, **Tutar** ve **Açıklama** girin
2. **Kaydet** butonuna basın
3. Kayıt listeye eklenir ve özet otomatik güncellenir

### Kayıt Düzenleme
1. Listeden düzenlemek istediğiniz kaydı tıklayın
2. Bilgiler forma yüklenir
3. Değişiklikleri yapıp **Güncelle** butonuna basın

### Kayıt Silme
1. Listeden silmek istediğiniz kaydı tıklayın
2. **Sil** butonuna basın
3. Onay verdikten sonra kayıt silinir

### Arama ve Filtreleme
1. Sağ taraftaki filtre bölümünden arama yapabilirsiniz
2. Tarih aralığı, metin veya gelir/gider türüne göre filtreleyin
3. **Ara** butonuna basın

---

## Veriler Nerede Saklanır?

Tüm veriler uygulama klasöründeki `h4wkmuhasebe.db` dosyasında saklanır. Bu dosya SQLite veritabanıdır.

- **Yedekleme:** `h4wkmuhasebe.db` dosyasını kopyalayın
- **Taşıma:** Uygulama klasörünün tamamını kopyalayın, yeni bilgisayarda aynı şekilde çalışır

---

## Teknik Bilgiler

| Özellik | Detay |
|---------|-------|
| Platform | Windows 10/11 (64-bit) |
| Framework | .NET 8 + WPF |
| Veritabanı | SQLite (yerel dosya) |
| Mimari | MVVM |
| Dil | C# |

---

## Lisans

Bu proje [MIT Lisansı](LICENSE) ile lisanslanmıştır. Herkes özgürce kullanabilir, değiştirebilir ve dağıtabilir.

---

<p align="center">
  <b>H4WK</b> — Basit, Hızlı, Güvenilir
</p>
