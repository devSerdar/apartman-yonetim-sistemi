using ApartmanYonetim.Core.Servisler;
using ApartmanYonetim.Core.Varliklar;
using ApartmanYonetim.Core.Yardimcilar;
using DevExpress.XtraReports.UI;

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

    protected override void IcerikCiz(XtraReport belge)
    {
        if (_borclular.Count == 0)
        {
            MetinEkle(belge, Yazi("Borcu bulunan daire yoktur.", 11));
            return;
        }

        decimal anapara = _borclular.Sum(b => b.Anapara);
        decimal gecikme = _borclular.Sum(b => b.Gecikme);
        OzetKutulariEkle(belge,
            ($"Aidat borcu ({_borclular.Count} daire)", anapara),
            ("Gecikme bedeli", gecikme),
            ("Genel toplam", anapara + gecikme));

        var tablo = new RaporTablosu(belge,
            new RaporKolonu("Daire", 2),
            new RaporKolonu("Sakin", 3),
            new RaporKolonu("Telefon", 2.4f),
            new RaporKolonu("Ay", 1, Saga: true),
            new RaporKolonu("Aidat", 2, Saga: true),
            new RaporKolonu("Gecikme", 2, Saga: true),
            new RaporKolonu("Toplam", 2, Saga: true));
        foreach (BorcluDaire borclu in _borclular)
        {
            tablo.SatirEkle(borclu.DaireEtiketi, borclu.SakinAdi, borclu.Telefon, borclu.BorcluAySayisi.ToString(),
                Bicim.Para(borclu.Anapara), Bicim.Para(borclu.Gecikme), Bicim.Para(borclu.Toplam));
        }
        tablo.ToplamEkle("TOPLAM", Bicim.Para(anapara), Bicim.Para(gecikme), Bicim.Para(anapara + gecikme));

        MetinEkle(belge, Yazi("Gecikme bedeli, son ödeme tarihinden sonraki her gün için kalan aidat üzerinden günlük olarak hesaplanır.",
            8.5f, renk: SolukYazi));
    }
}
