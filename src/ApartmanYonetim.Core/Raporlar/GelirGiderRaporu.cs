using ApartmanYonetim.Core.Varliklar;
using ApartmanYonetim.Core.Yardimcilar;
using QuestPDF.Fluent;

namespace ApartmanYonetim.Core.Raporlar;

/// <summary>Bir ayın kasa hareketleri, kategori toplamları ve devreden bakiyesi.</summary>
public class GelirGiderRaporu : Rapor
{
    private readonly Donem _donem;
    private readonly decimal _devreden;
    private readonly List<HesapKalemi> _hareketler;

    public GelirGiderRaporu(ApartmanAyari ayar, Donem donem, decimal devreden, List<HesapKalemi> hareketler)
        : base(ayar)
    {
        _donem = donem;
        _devreden = devreden;
        _hareketler = hareketler;
    }

    public override string Baslik => "AYLIK GELİR - GİDER RAPORU";
    public override string OnerilenDosyaAdi => $"Gelir-Gider-{_donem.Kod}.pdf";
    protected override string AltBaslik => $"Dönem: {_donem}";

    protected override void IcerikCiz(ColumnDescriptor sutun)
    {
        decimal gelir = _hareketler.Where(h => h.BakiyeEtkisi > 0).Sum(h => h.Tutar);
        decimal gider = _hareketler.Where(h => h.BakiyeEtkisi < 0).Sum(h => h.Tutar);

        sutun.Item().Row(satir =>
        {
            satir.Spacing(8);
            OzetKutusu(satir, "Önceki aydan devreden", _devreden);
            OzetKutusu(satir, "Toplam gelir", gelir);
            OzetKutusu(satir, "Toplam gider", gider);
            OzetKutusu(satir, "Ay sonu kasa bakiyesi", _devreden + gelir - gider);
        });

        KategoriTablosuCiz(sutun, gider);
        HareketTablosuCiz(sutun, gelir, gider);
    }

    private void KategoriTablosuCiz(ColumnDescriptor sutun, decimal toplamGider)
    {
        var kategoriler = _hareketler.OfType<Gider>()
            .GroupBy(g => g.KategoriAdi)
            .Select(g => (Ad: g.Key, Tutar: g.Sum(x => x.Tutar)))
            .OrderByDescending(k => k.Tutar)
            .ToList();
        if (kategoriler.Count == 0)
            return;

        sutun.Item().Text("Gider dağılımı").FontSize(11).SemiBold();
        sutun.Item().Table(tablo =>
        {
            tablo.ColumnsDefinition(k =>
            {
                k.RelativeColumn(4);
                k.RelativeColumn(2);
                k.RelativeColumn(1);
            });
            tablo.Header(baslik =>
            {
                baslik.Cell().Element(BaslikHucresi).Text("Kategori");
                baslik.Cell().Element(BaslikHucresi).AlignRight().Text("Tutar");
                baslik.Cell().Element(BaslikHucresi).AlignRight().Text("Oran");
            });
            foreach (var kategori in kategoriler)
            {
                tablo.Cell().Element(Hucre).Text(kategori.Ad);
                tablo.Cell().Element(Hucre).AlignRight().Text(Bicim.Para(kategori.Tutar));
                tablo.Cell().Element(Hucre).AlignRight()
                    .Text("%" + (kategori.Tutar / toplamGider * 100).ToString("0.0", Bicim.Turkce));
            }
        });
    }

    private void HareketTablosuCiz(ColumnDescriptor sutun, decimal gelir, decimal gider)
    {
        sutun.Item().Text("Kasa hareketleri").FontSize(11).SemiBold();
        if (_hareketler.Count == 0)
        {
            sutun.Item().Text("Bu dönemde kasa hareketi bulunmuyor.").FontColor(SolukYazi);
            return;
        }

        sutun.Item().Table(tablo =>
        {
            tablo.ColumnsDefinition(k =>
            {
                k.ConstantColumn(66);
                k.RelativeColumn();
                k.ConstantColumn(86);
                k.ConstantColumn(86);
            });
            tablo.Header(baslik =>
            {
                baslik.Cell().Element(BaslikHucresi).Text("Tarih");
                baslik.Cell().Element(BaslikHucresi).Text("Açıklama");
                baslik.Cell().Element(BaslikHucresi).AlignRight().Text("Gelir");
                baslik.Cell().Element(BaslikHucresi).AlignRight().Text("Gider");
            });
            // Ödeme ve gider aynı döngüde, ortak HesapKalemi tipi üzerinden yazdırılır.
            foreach (HesapKalemi hareket in _hareketler)
            {
                bool gelirMi = hareket.BakiyeEtkisi > 0;
                tablo.Cell().Element(Hucre).Text(Bicim.Tarih(hareket.Tarih));
                tablo.Cell().Element(Hucre).Text(hareket.Baslik);
                tablo.Cell().Element(Hucre).AlignRight().Text(gelirMi ? Bicim.Para(hareket.Tutar) : "");
                tablo.Cell().Element(Hucre).AlignRight().Text(gelirMi ? "" : Bicim.Para(hareket.Tutar));
            }
            tablo.Cell().ColumnSpan(2).Element(ToplamHucresi).Text("TOPLAM");
            tablo.Cell().Element(ToplamHucresi).AlignRight().Text(Bicim.Para(gelir));
            tablo.Cell().Element(ToplamHucresi).AlignRight().Text(Bicim.Para(gider));
        });
    }
}
