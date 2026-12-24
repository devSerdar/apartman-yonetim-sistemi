using System.Drawing;
using DevExpress.Drawing;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;

namespace ApartmanYonetim.Core.Raporlar;

/// <summary>Tablo kolonunun başlığı, diğer kolonlara göre genişliği ve hizası.</summary>
public record RaporKolonu(string Baslik, float Genislik, bool Saga = false);

/// <summary>
/// Raporlardaki tabloların ortak görünümü. Kolon başlıkları grup başlığı bandında durur;
/// tablo sonraki sayfaya taşarsa orada yeniden yazdırılır.
/// </summary>
public class RaporTablosu
{
    private const float AltBosluk = 16;

    private readonly RaporKolonu[] _kolonlar;
    private readonly DetailBand _detay;
    private readonly XRTable _satirlar;

    public RaporTablosu(XtraReport belge, params RaporKolonu[] kolonlar)
    {
        _kolonlar = kolonlar;

        XRTable basliklar = Rapor.TabloOlustur(belge);
        XRTableRow satir = Rapor.SatirEkle(basliklar, 30, kolonlar.Select(k => HucreOlustur(k.Baslik, k.Genislik, k.Saga)).ToArray());
        satir.BackColor = Rapor.AnaRenk;
        satir.ForeColor = Color.White;
        satir.Font = new DXFont(Rapor.YaziTipi, 9.5f, DXFontStyle.Bold);
        var baslikBandi = new GroupHeaderBand { HeightF = basliklar.HeightF, RepeatEveryPage = true };
        baslikBandi.Controls.Add(basliklar);

        _satirlar = Rapor.TabloOlustur(belge);
        DetailReportBand bolum = Rapor.BolumEkle(belge);
        bolum.Bands.Add(baslikBandi);
        _detay = (DetailBand)bolum.Bands[BandKind.Detail];
        _detay.Controls.Add(_satirlar);
    }

    public void SatirEkle(params string[] hucreler)
    {
        XRTableRow satir = Ekle(27, _kolonlar.Select((k, i) => HucreOlustur(hucreler[i], k.Genislik, k.Saga)));
        satir.Borders = BorderSide.Bottom;
        satir.BorderColor = Rapor.CizgiRengi;
        satir.BorderWidth = 1;
    }

    /// <summary>Tutarları son kolonlara, etiketi ise kalan ilk kolonları birleştirerek yazar.</summary>
    public void ToplamEkle(string etiket, params string[] tutarlar)
    {
        RaporKolonu[] tutarKolonlari = _kolonlar[^tutarlar.Length..];
        float etiketGenisligi = _kolonlar[..^tutarlar.Length].Sum(k => k.Genislik);
        XRTableRow satir = Ekle(30, tutarKolonlari.Select((k, i) => HucreOlustur(tutarlar[i], k.Genislik, k.Saga))
            .Prepend(HucreOlustur(etiket, etiketGenisligi, saga: false)));
        satir.BackColor = Rapor.AcikZemin;
        satir.Font = new DXFont(Rapor.YaziTipi, 9.5f, DXFontStyle.Bold);
    }

    private XRTableRow Ekle(float yukseklik, IEnumerable<XRTableCell> hucreler)
    {
        XRTableRow satir = Rapor.SatirEkle(_satirlar, yukseklik, hucreler.ToArray());
        _detay.HeightF = _satirlar.HeightF + AltBosluk;
        return satir;
    }

    private static XRTableCell HucreOlustur(string metin, float genislik, bool saga) => new()
    {
        Text = metin,
        Weight = genislik,
        Padding = new PaddingInfo(8, 8, 3, 3),
        TextAlignment = saga ? TextAlignment.MiddleRight : TextAlignment.MiddleLeft
    };
}
