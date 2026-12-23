# Apartman Yönetim Sistemi

Apartman ve site yöneticilerinin daire, sakin, aidat, tahsilat, gider, duyuru ve talepleri tek programdan takip etmesini sağlayan masaüstü uygulaması. YMH219 – Nesne Tabanlı Programlama dersi projesi olarak C# ve Windows Forms ile geliştirilmiştir.

![Ana sayfa](docs/ekran-goruntuleri/02-ana-sayfa.png)

## Özellikler

**Yönetici**

- Ana sayfada doluluk, tahakkuk, tahsilat, alacak, gider ve kasa özeti
- Blok, daire ve sakin (ev sahibi / kiracı) kayıtları, arama ve filtreleme; taşınan sakini işaretleme ve geri alma
- Seçilen ayda oturulan tüm dairelere toplu aidat tahakkuku (geçmiş aylarda borç, o ay dairede oturan kişiye yazılır); aynı ay ikinci kez yazılamaz
- Günlük işleyen gecikme bedeli
- Nakit, havale veya kartla tam ya da kısmi tahsilat ve PDF makbuz
- Kategorili gider takibi
- Duyuru yayınlama, talepleri yanıtlama
- Aylık gelir - gider raporu ve gecikme bedeli seçilen tarihe göre hesaplanan güncel borçlu daireler listesi (PDF)
- Kullanıcı hesapları ve parola sıfırlama

**Sakin**

- Kendi aidatlarını, borcunu ve ödeme geçmişini görme, makbuzunu PDF olarak alma
- Duyuruları okuma
- Arıza, şikayet veya öneri bildirme ve yanıtını takip etme

## Gecikme bedeli kuralı

Son ödeme tarihinden sonraki her gün için `kalan aidat x aylık oran / 30` kadar gecikme bedeli işler. Aylık oran varsayılan olarak %5'tir ve Aidat Ayarları ekranından değiştirilebilir. Kısmi ödemede önce birikmiş gecikme bedeli, sonra aidat kapanır; gecikme kalan tutar üzerinden işlemeye devam eder.

## Kullanılan teknolojiler

| Teknoloji | Kullanım amacı |
|---|---|
| C# / .NET 10 | Uygulama dili ve çalışma ortamı |
| Windows Forms | Kullanıcı arayüzü |
| SQLite, Microsoft.Data.Sqlite (ADO.NET) | Veritabanı |
| QuestPDF (Community lisansı) | PDF çıktıları |
| xUnit | Birim testleri |

## Derleme ve çalıştırma

Gereksinim: Windows ve [.NET 10 SDK](https://dotnet.microsoft.com/download) (veya .NET 10 destekli Visual Studio).

```
dotnet build ApartmanYonetim.sln -c Release
dotnet run --project src/ApartmanYonetim.UI
```

Visual Studio'da `ApartmanYonetim.sln` açılıp `ApartmanYonetim.UI` başlangıç projesi yapılır. Formları tasarımcıda açmadan önce çözüm bir kez derlenmelidir; çünkü formlar ortak `FrmTaban` sınıfından türer.

Testler:

```
dotnet test ApartmanYonetim.sln
```

Ekran görüntülerini ve örnek PDF'leri yeniden üretmek için:

```
dotnet run --project tools/EkranGoruntusu
```

## Deneme hesapları

| Rol | Kullanıcı adı | Parola |
|---|---|---|
| Yönetici | `admin` | `admin123` |
| Sakin | `sakin1` | `sakin123` |

## Veritabanı

İlk çalıştırmada `%LocalAppData%\ApartmanYonetim\apartman.db` dosyası oluşturulur ve kurgusal örnek verilerle doldurulur. Program kapalıyken bu dosya silinirse bir sonraki açılışta örnek veriler yeniden yüklenir.

## Klasör yapısı

```
ApartmanYonetim.sln
src/
  ApartmanYonetim.Core/     İş mantığı (arayüzden bağımsız)
    Varliklar/              Varlık sınıfları ve enum'lar
    Arayuzler/              Repository, rapor ve işlem arayüzleri
    Veri/                   SQLite şeması ve repository sınıfları
    Servisler/              İş kuralları
    Raporlar/               PDF raporları
    Istisnalar/             Özel hata sınıfları
    Yardimcilar/            Doğrulama, parola ve biçim yardımcıları
  ApartmanYonetim.UI/       Windows Forms uygulaması
    Formlar/                Tüm formlar
    Kontroller/             Özel kontroller
    Yardimcilar/            Tema, liste ve PDF kaydetme yardımcıları
tests/ApartmanYonetim.Tests/  Birim testleri
tools/EkranGoruntusu/         Ekran görüntüsü ve örnek PDF üreten araç
docs/                         Ekran görüntüleri ve örnek PDF'ler
```
