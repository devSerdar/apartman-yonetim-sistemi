using ApartmanYonetim.Core.Arayuzler;
using ApartmanYonetim.Core.Varliklar;

namespace ApartmanYonetim.Core.Servisler;

/// <summary>Ana sayfadaki göstergelerin değerleri.</summary>
public record GostergeOzeti(
    int DaireSayisi, int DoluDaire, int BosDaire, int SakinSayisi,
    decimal AyTahakkuk, decimal AyTahsilat, decimal ToplamBorc,
    decimal AyGider, decimal KasaBakiyesi, int AcikTalep);

/// <summary>Ana sayfa özeti ile kasa hareketlerini hesaplar.</summary>
public class OzetServisi
{
    private readonly IDaireRepository _daireler;
    private readonly ISakinRepository _sakinler;
    private readonly IOdemeRepository _odemeler;
    private readonly IRepository<Gider> _giderler;
    private readonly ITalepRepository _talepler;
    private readonly AidatServisi _aidatServisi;

    public OzetServisi(IDaireRepository daireler, ISakinRepository sakinler, IOdemeRepository odemeler,
        IRepository<Gider> giderler, ITalepRepository talepler, AidatServisi aidatServisi)
    {
        _daireler = daireler;
        _sakinler = sakinler;
        _odemeler = odemeler;
        _giderler = giderler;
        _talepler = talepler;
        _aidatServisi = aidatServisi;
    }

    /// <summary>Tüm gelir ve giderleri ortak ata sınıf üzerinden tek listede toplar.</summary>
    public List<HesapKalemi> KasaHareketleri()
    {
        var hareketler = new List<HesapKalemi>();
        hareketler.AddRange(_odemeler.TumunuGetir());
        hareketler.AddRange(_giderler.TumunuGetir());
        return hareketler.OrderBy(h => h.Tarih).ToList();
    }

    public GostergeOzeti OzetGetir(DateTime tarih)
    {
        Donem buAy = Donem.TarihtenOlustur(tarih);
        List<Daire> daireler = _daireler.TumunuGetir();
        int dolu = daireler.Count(d => d.Durum == DaireDurumu.Dolu);

        List<BorcSatiri> tumBorclar = _aidatServisi.Listele(new AidatFiltresi(), tarih);
        List<BorcSatiri> buAyBorclari = tumBorclar.Where(b => b.Aidat.Donem == buAy).ToList();
        List<HesapKalemi> kasa = KasaHareketleri();

        return new GostergeOzeti(
            DaireSayisi: daireler.Count,
            DoluDaire: dolu,
            BosDaire: daireler.Count - dolu,
            SakinSayisi: _sakinler.AktifleriGetir().Count,
            AyTahakkuk: buAyBorclari.Sum(b => b.Tutar),
            AyTahsilat: buAyBorclari.Sum(b => b.Odenen),
            ToplamBorc: tumBorclar.Sum(b => b.Toplam),
            AyGider: kasa.OfType<Gider>().Where(g => Donem.TarihtenOlustur(g.Tarih) == buAy).Sum(g => g.Tutar),
            // Çok biçimlilik: her hareket bakiyeye etkisini kendi bilir.
            KasaBakiyesi: kasa.Sum(h => h.BakiyeEtkisi),
            AcikTalep: _talepler.TumunuGetir().Count(t => t.Durum != TalepDurumu.Cozuldu));
    }
}
