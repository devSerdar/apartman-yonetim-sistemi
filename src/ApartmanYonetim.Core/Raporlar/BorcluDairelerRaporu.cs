using ApartmanYonetim.Core.Servisler;
using ApartmanYonetim.Core.Varliklar;
using ApartmanYonetim.Core.Yardimcilar;
using QuestPDF.Fluent;

namespace ApartmanYonetim.Core.Raporlar;

/// <summary>Borcu bulunan dairelerin listesi.</summary>
public class BorcluDairelerRaporu : Rapor
{
    private readonly DateTime _tarih;
    private readonly List<BorcluDaire> _borclular;

    public BorcluDairelerRaporu(ApartmanAyari ayar, DateTime tarih, List<BorcluDaire> borclular) : base(ayar)
    {
        _tarih = tarih;
        _borclular = borclular;
    }

    public override string Baslik => "BORÇLU DAİRELER LİSTESİ";
    public override string OnerilenDosyaAdi => $"Borclu-Daireler-{_tarih:yyyy-MM-dd}.pdf";
    protected override string AltBaslik => $"Güncel borçlar, gecikme bedeli {Bicim.Tarih(_tarih)} tarihine göre";

    protected override void IcerikCiz(ColumnDescriptor sutun)
    {
        if (_borclular.Count == 0)
        {
            sutun.Item().Text("Borcu bulunan daire yoktur.").FontSize(11);
            return;
        }

        decimal anapara = _borclular.Sum(b => b.Anapara);
        decimal gecikme = _borclular.Sum(b => b.Gecikme);
        sutun.Item().Row(satir =>
        {
            satir.Spacing(8);
            OzetKutusu(satir, $"Aidat borcu ({_borclular.Count} daire)", anapara);
            OzetKutusu(satir, "Gecikme bedeli", gecikme);
            OzetKutusu(satir, "Genel toplam", anapara + gecikme);
        });

        sutun.Item().Table(tablo =>
        {
            tablo.ColumnsDefinition(k =>
            {
                k.RelativeColumn(2);
                k.RelativeColumn(3);
                k.RelativeColumn(2.4f);
                k.RelativeColumn(1);
                k.RelativeColumn(2);
                k.RelativeColumn(2);
                k.RelativeColumn(2);
            });
            tablo.Header(baslik =>
            {
                baslik.Cell().Element(BaslikHucresi).Text("Daire");
                baslik.Cell().Element(BaslikHucresi).Text("Sakin");
                baslik.Cell().Element(BaslikHucresi).Text("Telefon");
                baslik.Cell().Element(BaslikHucresi).AlignRight().Text("Ay");
                baslik.Cell().Element(BaslikHucresi).AlignRight().Text("Aidat");
                baslik.Cell().Element(BaslikHucresi).AlignRight().Text("Gecikme");
                baslik.Cell().Element(BaslikHucresi).AlignRight().Text("Toplam");
            });
            foreach (BorcluDaire borclu in _borclular)
            {
                tablo.Cell().Element(Hucre).Text(borclu.DaireEtiketi);
                tablo.Cell().Element(Hucre).Text(borclu.SakinAdi);
                tablo.Cell().Element(Hucre).Text(borclu.Telefon);
                tablo.Cell().Element(Hucre).AlignRight().Text(borclu.BorcluAySayisi.ToString());
                tablo.Cell().Element(Hucre).AlignRight().Text(Bicim.Para(borclu.Anapara));
                tablo.Cell().Element(Hucre).AlignRight().Text(Bicim.Para(borclu.Gecikme));
                tablo.Cell().Element(Hucre).AlignRight().Text(Bicim.Para(borclu.Toplam));
            }
            tablo.Cell().ColumnSpan(4).Element(ToplamHucresi).Text("TOPLAM");
            tablo.Cell().Element(ToplamHucresi).AlignRight().Text(Bicim.Para(anapara));
            tablo.Cell().Element(ToplamHucresi).AlignRight().Text(Bicim.Para(gecikme));
            tablo.Cell().Element(ToplamHucresi).AlignRight().Text(Bicim.Para(anapara + gecikme));
        });

        ApartmanNotuCiz(sutun);
    }

    private static void ApartmanNotuCiz(ColumnDescriptor sutun)
        => sutun.Item().Text("Gecikme bedeli, son ödeme tarihinden sonraki her gün için kalan aidat üzerinden günlük olarak hesaplanır.")
            .FontSize(8.5f).FontColor(SolukYazi);
}
