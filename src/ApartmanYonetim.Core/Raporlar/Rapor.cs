using System.Drawing;
using ApartmanYonetim.Core.Arayuzler;
using ApartmanYonetim.Core.Varliklar;
using ApartmanYonetim.Core.Yardimcilar;
using DevExpress.Drawing;
using DevExpress.Drawing.Printing;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;

namespace ApartmanYonetim.Core.Raporlar;

/// <summary>
/// Tüm raporların soyut atası. Sayfa düzeni, üst ve alt bilgi burada bir kez yazılır;
/// her rapor yalnızca kendi içeriğini çizer. Ölçüler inçin yüzde biri cinsindendir.
/// </summary>
public abstract class Rapor : IRapor
{
    private const float KenarBoslugu = 50;
    // DevExpress deneme sürümü her sayfanın en üstüne beş satırlık bir uyarı yazar; başlık bu yazının altından başlar.
    private const float UstBosluk = 100;
    private const float AltBosluk = 40;
    private const float BolumBoslugu = 16;

    internal const string YaziTipi = "Segoe UI";
    internal static readonly Color AnaRenk = Color.FromArgb(15, 118, 110);
    internal static readonly Color AcikZemin = Color.FromArgb(240, 245, 244);
    internal static readonly Color CizgiRengi = Color.FromArgb(213, 221, 220);
    protected static readonly Color SolukYazi = Color.FromArgb(91, 103, 102);

    private readonly ApartmanAyari _ayar;
    private readonly DateTime _olusturma = DateTime.Now;

    protected Rapor(ApartmanAyari ayar)
    {
        _ayar = ayar;
    }

    public abstract string Baslik { get; }
    public abstract string OnerilenDosyaAdi { get; }

    /// <summary>Başlığın altında görünen açıklama (dönem, tarih vb.).</summary>
    protected abstract string AltBaslik { get; }

    /// <summary>Raporların çoğu A4'tür; farklı boyut isteyen alt sınıf bunu ezer.</summary>
    protected virtual DXPaperKind SayfaBoyutu => DXPaperKind.A4;

    /// <summary>Sayfa dik durur; yatay isteyen alt sınıf bunu ezer.</summary>
    protected virtual bool Yatay => false;

    /// <summary>Raporun gövdesini çizer.</summary>
    protected abstract void IcerikCiz(XtraReport belge);

    /// <summary>Sayfayı, üst ve alt bilgiyi kurar; gövdeyi alt sınıfın IcerikCiz metoduna bırakır.</summary>
    public XtraReport BelgeOlustur()
    {
        var belge = new XtraReport
        {
            ReportUnit = ReportUnit.HundredthsOfAnInch,
            PaperKind = SayfaBoyutu,
            Landscape = Yatay,
            Margins = new DXMargins(KenarBoslugu, KenarBoslugu, UstBosluk, AltBosluk),
            Font = new DXFont(YaziTipi, 9.5f),
            DisplayName = Path.GetFileNameWithoutExtension(OnerilenDosyaAdi)
        };
        belge.ExportOptions.Pdf.DocumentOptions.Title = Baslik;
        belge.Bands.AddRange(
        [
            new TopMarginBand { HeightF = UstBosluk },
            UstBilgiCiz(belge),
            new DetailBand { HeightF = 0 },
            AltBilgiCiz(belge),
            new BottomMarginBand { HeightF = AltBosluk }
        ]);
        IcerikCiz(belge);
        return belge;
    }

    public void PdfKaydet(string dosyaYolu)
    {
        // Rapor önce bellekte hazırlanır; hazırlanamazsa seçilen dosyanın eski hali bozulmaz.
        using XtraReport belge = BelgeOlustur();
        using var bellek = new MemoryStream();
        belge.ExportToPdf(bellek);
        File.WriteAllBytes(dosyaYolu, bellek.ToArray());
    }

    /// <summary>Kenar boşlukları dışında kalan sayfa genişliği.</summary>
    internal static float IcerikGenisligi(XtraReport belge) => belge.PageWidthF - 2 * KenarBoslugu;

    private PageHeaderBand UstBilgiCiz(XtraReport belge)
    {
        XRTable tablo = TabloOlustur(belge);
        SatirEkle(tablo, 24,
            Yazi(_ayar.ApartmanAdi, 13, kalin: true, AnaRenk),
            Yazi(Baslik, 13, kalin: true, saga: true));
        XRTableRow altSatir = SatirEkle(tablo, 24,
            Yazi(_ayar.Adres, 8.5f, renk: SolukYazi),
            Yazi(AltBaslik, 8.5f, renk: SolukYazi, saga: true));
        altSatir.Borders = BorderSide.Bottom;
        altSatir.BorderColor = AnaRenk;
        altSatir.BorderWidth = 2;

        var bant = new PageHeaderBand();
        bant.Controls.Add(tablo);
        bant.HeightF = 48 + BolumBoslugu;
        return bant;
    }

    private PageFooterBand AltBilgiCiz(XtraReport belge)
    {
        float genislik = IcerikGenisligi(belge);
        var yaziTipi = new DXFont(YaziTipi, 8);
        var bant = new PageFooterBand { HeightF = 30 };
        bant.Controls.AddRange(
        [
            new XRLine { BoundsF = new RectangleF(0, 8, genislik, 2), ForeColor = CizgiRengi, LineWidth = 1 },
            new XRLabel
            {
                Text = $"Oluşturma: {_olusturma:dd.MM.yyyy HH:mm}",
                BoundsF = new RectangleF(0, 12, genislik / 2, 18),
                Font = yaziTipi,
                ForeColor = SolukYazi
            },
            new XRPageInfo
            {
                PageInfo = PageInfo.NumberOfTotal,
                TextFormatString = "Sayfa {0} / {1}",
                BoundsF = new RectangleF(genislik / 2, 12, genislik / 2, 18),
                Font = yaziTipi,
                ForeColor = SolukYazi,
                TextAlignment = TextAlignment.TopRight
            }
        ]);
        return bant;
    }

    // Alt sınıfların içeriklerini kurarken ortak kullandığı parçalar.

    /// <summary>Belgenin sonuna yeni bir bölüm ekler. Bölümler sayfada eklenme sırasıyla alt alta dizilir.</summary>
    internal static DetailReportBand BolumEkle(XtraReport belge)
    {
        var bolum = new DetailReportBand { Level = belge.Bands.OfType<DetailReportBand>().Count() };
        bolum.Bands.Add(new DetailBand { HeightF = 0 });
        belge.Bands.Add(bolum);
        return bolum;
    }

    /// <summary>Tek parça halinde kalması gereken bir kontrolü, altında boşluk bırakarak yeni bölüm olarak ekler.</summary>
    protected static void KontrolEkle(XtraReport belge, XRControl kontrol, float altBosluk = BolumBoslugu)
    {
        Band detay = BolumEkle(belge).Bands[BandKind.Detail];
        detay.KeepTogether = true;
        detay.Controls.Add(kontrol);
        detay.HeightF = kontrol.BottomF + altBosluk;
    }

    /// <summary>İçerik genişliğinde tek bir yazı ekler (başlık, not, "kayıt yok" açıklaması).</summary>
    protected static void MetinEkle(XtraReport belge, XRTableCell yazi, float altBosluk = BolumBoslugu)
    {
        XRTable tablo = TabloOlustur(belge);
        SatirEkle(tablo, 20, yazi);
        KontrolEkle(belge, tablo, altBosluk);
    }

    /// <summary>İçerik genişliğinde, satırları sonradan eklenen boş bir tablo verir.</summary>
    protected internal static XRTable TabloOlustur(XtraReport belge)
        => new() { WidthF = IcerikGenisligi(belge), HeightF = 0 };

    protected internal static XRTableRow SatirEkle(XRTable tablo, float yukseklik, params XRTableCell[] hucreler)
    {
        var satir = new XRTableRow { HeightF = yukseklik };
        satir.Cells.AddRange(hucreler);
        float tabloYuksekligi = tablo.Rows.Cast<XRTableRow>().Sum(s => s.HeightF) + yukseklik;
        // Tablo, BeginInit - EndInit dışında satır yüksekliklerini kendiliğinden yeniden dağıtır.
        tablo.BeginInit();
        tablo.Rows.Add(satir);
        tablo.HeightF = tabloYuksekligi;
        tablo.EndInit();
        return satir;
    }

    protected static XRTableCell Yazi(string metin, float boyut = 9.5f, bool kalin = false, Color renk = default, bool saga = false)
        => new()
        {
            Text = metin,
            Font = new DXFont(YaziTipi, boyut, kalin ? DXFontStyle.Bold : DXFontStyle.Regular),
            ForeColor = renk.IsEmpty ? Color.Black : renk,
            TextAlignment = saga ? TextAlignment.TopRight : TextAlignment.TopLeft
        };

    /// <summary>Etiket ve tutarlardan oluşan özet kutularını yan yana çizer.</summary>
    protected static void OzetKutulariEkle(XtraReport belge, params (string Etiket, decimal Tutar)[] kutular)
    {
        const float aralik = 11;
        float genislik = (IcerikGenisligi(belge) - aralik * (kutular.Length - 1)) / kutular.Length;
        var panel = new XRPanel { WidthF = IcerikGenisligi(belge), HeightF = 56 };
        for (int i = 0; i < kutular.Length; i++)
        {
            float x = i * (genislik + aralik);
            panel.Controls.Add(KutuYazisi(kutular[i].Etiket, new RectangleF(x, 0, genislik, 27), 8.5f, false));
            panel.Controls.Add(KutuYazisi(Bicim.Para(kutular[i].Tutar), new RectangleF(x, 27, genislik, 29), 12, true));
        }
        KontrolEkle(belge, panel);
    }

    private static XRLabel KutuYazisi(string metin, RectangleF yer, float boyut, bool kalin) => new()
    {
        Text = metin,
        BoundsF = yer,
        BackColor = AcikZemin,
        Font = new DXFont(YaziTipi, boyut, kalin ? DXFontStyle.Bold : DXFontStyle.Regular),
        ForeColor = kalin ? Color.Black : SolukYazi,
        Padding = kalin ? new PaddingInfo(11, 11, 0, 6) : new PaddingInfo(11, 11, 8, 0),
        CanGrow = false
    };
}
