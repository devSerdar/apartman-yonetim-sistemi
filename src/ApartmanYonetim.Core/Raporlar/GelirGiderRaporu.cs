using ApartmanYonetim.Core.Varliklar;
using ApartmanYonetim.Core.Yardimcilar;
using DevExpress.XtraReports.UI;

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

    protected override void IcerikCiz(XtraReport belge)
    {
        decimal gelir = _hareketler.Where(h => h.BakiyeEtkisi > 0).Sum(h => h.Tutar);
        decimal gider = _hareketler.Where(h => h.BakiyeEtkisi < 0).Sum(h => h.Tutar);

        OzetKutulariEkle(belge,
            ("Önceki aydan devreden", _devreden),
            ("Toplam gelir", gelir),
            ("Toplam gider", gider),
            ("Ay sonu kasa bakiyesi", _devreden + gelir - gider));

        KategoriTablosuCiz(belge, gider);
        HareketTablosuCiz(belge, gelir, gider);
    }

    private void KategoriTablosuCiz(XtraReport belge, decimal toplamGider)
    {
        var kategoriler = _hareketler.OfType<Gider>()
            .GroupBy(g => g.KategoriAdi)
            .Select(g => (Ad: g.Key, Tutar: g.Sum(x => x.Tutar)))
            .OrderByDescending(k => k.Tutar)
            .ToList();
        if (kategoriler.Count == 0)
            return;

        MetinEkle(belge, Yazi("Gider dağılımı", 11, kalin: true), altBosluk: 6);
        var tablo = new RaporTablosu(belge,
            new RaporKolonu("Kategori", 4),
            new RaporKolonu("Tutar", 2, Saga: true),
            new RaporKolonu("Oran", 1, Saga: true));
        foreach (var kategori in kategoriler)
        {
            tablo.SatirEkle(kategori.Ad, Bicim.Para(kategori.Tutar),
                "%" + (kategori.Tutar / toplamGider * 100).ToString("0.0", Bicim.Turkce));
        }
    }

    private void HareketTablosuCiz(XtraReport belge, decimal gelir, decimal gider)
    {
        MetinEkle(belge, Yazi("Kasa hareketleri", 11, kalin: true), altBosluk: 6);
        if (_hareketler.Count == 0)
        {
            MetinEkle(belge, Yazi("Bu dönemde kasa hareketi bulunmuyor.", renk: SolukYazi));
            return;
        }

        var tablo = new RaporTablosu(belge,
            new RaporKolonu("Tarih", 1),
            new RaporKolonu("Açıklama", 4),
            new RaporKolonu("Gelir", 1.4f, Saga: true),
            new RaporKolonu("Gider", 1.4f, Saga: true));
        // Ödeme ve gider aynı döngüde, ortak HesapKalemi tipi üzerinden yazdırılır.
        foreach (HesapKalemi hareket in _hareketler)
        {
            bool gelirMi = hareket.BakiyeEtkisi > 0;
            string tutar = Bicim.Para(hareket.Tutar);
            tablo.SatirEkle(Bicim.Tarih(hareket.Tarih), hareket.Baslik, gelirMi ? tutar : "", gelirMi ? "" : tutar);
        }
        tablo.ToplamEkle("TOPLAM", Bicim.Para(gelir), Bicim.Para(gider));
    }
}
