# Apartman Yönetim Sistemi

Apartman ve site yöneticilerinin daire, sakin, aidat, tahsilat, gider, duyuru ve talepleri tek programdan takip etmesini sağlayan masaüstü uygulaması. YMH219 – Nesne Tabanlı Programlama dersi projesi olarak C#, Windows Forms ve DevExpress WinForms bileşenleriyle geliştirilmiştir.

Proje sayfası (gösteri videosu, sunum ve projenin yapılışı): <https://devserdar.github.io/apartman-yonetim-sistemi/>

![Ana sayfa](docs/ekran-goruntuleri/02-ana-sayfa.png)

## Proje belgeleri

- Final raporu: [PDF](docs/rapor/Apartman-Yonetim-Sistemi-Final-Raporu.pdf) · [Word](docs/rapor/Apartman-Yonetim-Sistemi-Final-Raporu.docx)
- Sunum: [PowerPoint](docs/sunum/Apartman-Yonetim-Sistemi-Sunum.pptx) · [PDF](docs/sunum/Apartman-Yonetim-Sistemi-Sunum.pdf)
- Diyagramlar (UML, ER, Gantt): [docs/diyagramlar](docs/diyagramlar)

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
| Windows Forms | Masaüstü uygulama altyapısı |
| DevExpress WinForms 26.2 (`DevExpress.Win.Grid` paketi) | Kullanıcı arayüzü bileşenleri ve rapor önizlemesi |
| SQLite, Microsoft.Data.Sqlite (ADO.NET) | Veritabanı |
| DevExpress Reporting 26.2 (`DevExpress.Reporting.Core` paketi) | Raporlar ve PDF çıktıları |
| xUnit | Birim testleri |

## Kullanılan DevExpress bileşenleri

| Bileşen | Kullanım yeri ve amacı |
|---|---|
| `XtraForm`, `XtraUserControl` | Tüm formların atası `FrmTaban` ve özet kartı `BilgiKarti` |
| `GridControl` + `GridView` | Tüm listeler: sıralama, footer toplamları, arama paneli (Aidatlar, Kullanıcılar), otomatik filtre satırı (Giderler), onay kutulu satır seçimi (Tahsilat) |
| `AccordionControl` | Ana penceredeki, role göre süzülen sol menü |
| `TextEdit`, `MemoEdit`, `SearchControl` | Metin, çok satırlı metin ve sakin arama alanları |
| `ComboBoxEdit`, `LookUpEdit` | Sabit seçenekler; veritabanı kayıtlarından (daire, blok, sakin, makbuz) çok kolonlu seçim |
| `DateEdit`, `SpinEdit`, `CheckEdit` | Tarih, sayı ve evet - hayır alanları. `TarihKutusu` (`DateEdit`) ve `ParaKutusu` (`SpinEdit`) bunlardan türetilir: para alanında nokta yalnızca binlik ayırıcıdır, silme tuşları tarihi yanlış bir güne çevirmez |
| `SimpleButton`, `LabelControl`, `PanelControl`, `GroupControl`, `TablePanel` | Düğmeler, yazılar ve yerleşim |
| `XtraMessageBox`, `DXErrorProvider`, `AlertControl` | Mesaj ve onay kutuları, hatalı alanı işaretleme, "Kaydedildi" bildirimi |
| `SplashScreenManager` | Rapor hazırlanırken bekleme animasyonu |
| `XtraReport` | Makbuz, borçlu listesi ve aylık rapor. İçerik bantlara (`PageHeaderBand`, `DetailReportBand`, `GroupHeaderBand`, `PageFooterBand`) `XRTable`, `XRLabel`, `XRPanel`, `XRLine` ve `XRPageInfo` ile yerleştirilir |
| `DocumentViewer` | Rapor önizleme penceresi: sayfalar arasında gezinme, yakınlaştırma, yazdırma |

Görünüm (WXI Compact skin ve yazı tipi) `Yardimcilar/Tema.cs` içinde tek yerden ayarlanır; vurgu rengi de bu sınıfta tanımlıdır, ancak aynı renk form tasarım dosyalarında (`*.Designer.cs`) ayrıca yazılıdır. DevExpress'in kendi metinleri projedeki `DevExpress_Localization.tr.resx` dosyasından Türkçe okunur. Raporlar DevExpress Reporting ile hazırlanır, önce önizleme penceresinde gösterilir ve oradan yazdırılır veya PDF olarak kaydedilir.

Paketler nuget.org'dan iner. Bilgisayarda DevExpress lisans anahtarı yoksa derleme `DX1000` ve `DX1001` deneme sürümü uyarılarını verir ve program açılırken DevExpress'in deneme sürümü penceresi görünebilir. Rapor önizlemesinde ve PDF dosyalarında her sayfanın üstünde DevExpress'in kırmızı deneme sürümü yazısı yer alır.

## Derleme ve çalıştırma

Gereksinim: Windows ve [.NET 10 SDK](https://dotnet.microsoft.com/download) (veya .NET 10 destekli Visual Studio).

```
dotnet build ApartmanYonetim.sln -c Release
dotnet run --project src/ApartmanYonetim.UI
```

Visual Studio 2026'da (".NET masaüstü geliştirme" iş yüküyle) `ApartmanYonetim.sln` açılır; başlangıç projesi `ApartmanYonetim.UI`'dir. Formları tasarımcıda açmadan önce çözüm bir kez derlenmelidir (Ctrl+Shift+B); çünkü formlar ortak `FrmTaban` sınıfından türer. Derlemeden form açılırsa tasarımcı hata sayfası gösterir; bu durumda çözüm derlenip Visual Studio yeniden başlatılmalıdır. Tasarımcının DevExpress bileşenleri NuGet paketleriyle gelir, ayrıca kurulum gerekmez.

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
    DevExpress_Localization*.resx  DevExpress metinlerinin Türkçesi
tests/ApartmanYonetim.Tests/  Birim testleri
tools/EkranGoruntusu/         Ekran görüntüsü ve örnek PDF üreten araç
docs/                         Ekran görüntüleri ve örnek PDF'ler
```
