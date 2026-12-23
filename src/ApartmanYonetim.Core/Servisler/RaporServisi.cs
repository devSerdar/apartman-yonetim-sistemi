using ApartmanYonetim.Core.Arayuzler;
using ApartmanYonetim.Core.Raporlar;
using ApartmanYonetim.Core.Varliklar;

namespace ApartmanYonetim.Core.Servisler;

/// <summary>Raporların verisini toplar ve ilgili rapor nesnesini üretir.</summary>
public class RaporServisi
{
    private readonly IAyarRepository _ayarlar;
    private readonly OzetServisi _ozetServisi;
    private readonly AidatServisi _aidatServisi;

    public RaporServisi(IAyarRepository ayarlar, OzetServisi ozetServisi, AidatServisi aidatServisi)
    {
        _ayarlar = ayarlar;
        _ozetServisi = ozetServisi;
        _aidatServisi = aidatServisi;
    }

    public IRapor MakbuzOlustur(Odeme odeme) => new MakbuzRaporu(_ayarlar.Getir(), odeme);

    public IRapor GelirGiderOlustur(Donem donem)
    {
        List<HesapKalemi> hareketler = _ozetServisi.KasaHareketleri();
        decimal devreden = hareketler.Where(h => h.Tarih < donem.IlkGun).Sum(h => h.BakiyeEtkisi);
        List<HesapKalemi> ayinHareketleri = hareketler
            .Where(h => Donem.TarihtenOlustur(h.Tarih) == donem).ToList();
        return new GelirGiderRaporu(_ayarlar.Getir(), donem, devreden, ayinHareketleri);
    }

    public IRapor BorcluListesiOlustur(DateTime tarih)
        => new BorcluDairelerRaporu(_ayarlar.Getir(), tarih, _aidatServisi.BorcluDaireler(tarih));
}
