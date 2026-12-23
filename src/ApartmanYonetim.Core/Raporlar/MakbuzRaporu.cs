using ApartmanYonetim.Core.Varliklar;
using ApartmanYonetim.Core.Yardimcilar;
using QuestPDF.Fluent;
using QuestPDF.Helpers;

namespace ApartmanYonetim.Core.Raporlar;

/// <summary>Tek bir tahsilatın makbuzu (yatay A5).</summary>
public class MakbuzRaporu : Rapor
{
    private readonly Odeme _odeme;

    public MakbuzRaporu(ApartmanAyari ayar, Odeme odeme) : base(ayar)
    {
        _odeme = odeme;
    }

    public override string Baslik => "TAHSİLAT MAKBUZU";
    public override string OnerilenDosyaAdi => $"Makbuz-{_odeme.MakbuzNo}.pdf";
    protected override string AltBaslik => $"Makbuz No: {_odeme.MakbuzNo}";
    protected override PageSize SayfaBoyutu => PageSizes.A5.Landscape();

    protected override void IcerikCiz(ColumnDescriptor sutun)
    {
        sutun.Item().Row(satir =>
        {
            satir.RelativeItem().Column(s =>
            {
                s.Item().Text(m => { m.Span("Ödeyen: ").SemiBold(); m.Span(_odeme.SakinAdi); });
                s.Item().Text(m => { m.Span("Daire: ").SemiBold(); m.Span(_odeme.DaireEtiketi); });
            });
            satir.RelativeItem().Column(s =>
            {
                s.Item().Text(m => { m.Span("Ödeme tarihi: ").SemiBold(); m.Span(Bicim.Tarih(_odeme.Tarih)); });
                s.Item().Text(m => { m.Span("Ödeme yöntemi: ").SemiBold(); m.Span(_odeme.YontemAdi); });
            });
        });

        sutun.Item().Table(tablo =>
        {
            tablo.ColumnsDefinition(k =>
            {
                k.RelativeColumn(3);
                k.RelativeColumn(2);
                k.RelativeColumn(2);
                k.RelativeColumn(2);
            });
            tablo.Header(baslik =>
            {
                baslik.Cell().Element(BaslikHucresi).Text("Dönem");
                baslik.Cell().Element(BaslikHucresi).AlignRight().Text("Aidat");
                baslik.Cell().Element(BaslikHucresi).AlignRight().Text("Gecikme bedeli");
                baslik.Cell().Element(BaslikHucresi).AlignRight().Text("Ödenen");
            });
            foreach (OdemeKalemi kalem in _odeme.Kalemler)
            {
                tablo.Cell().Element(Hucre).Text(kalem.Donem.ToString());
                tablo.Cell().Element(Hucre).AlignRight().Text(Bicim.Para(kalem.AnaparaPayi));
                tablo.Cell().Element(Hucre).AlignRight().Text(Bicim.Para(kalem.GecikmePayi));
                tablo.Cell().Element(Hucre).AlignRight().Text(Bicim.Para(kalem.Toplam));
            }
            tablo.Cell().ColumnSpan(3).Element(ToplamHucresi).Text("TOPLAM TAHSİL EDİLEN");
            tablo.Cell().Element(ToplamHucresi).AlignRight().Text(Bicim.Para(_odeme.Tutar));
        });

        if (_odeme.Aciklama.Length > 0)
            sutun.Item().Text(m => { m.Span("Açıklama: ").SemiBold(); m.Span(_odeme.Aciklama); });

        sutun.Item().PaddingTop(16).AlignRight().Width(170).Column(s =>
        {
            s.Item().AlignCenter().Text("Tahsil eden").SemiBold();
            s.Item().PaddingTop(30).BorderTop(0.5f).PaddingTop(3).AlignCenter()
                .Text("Apartman Yönetimi / İmza").FontSize(8.5f).FontColor(SolukYazi);
        });
    }
}
