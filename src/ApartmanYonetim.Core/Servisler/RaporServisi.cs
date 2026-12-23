using ApartmanYonetim.Core.Arayuzler;
using ApartmanYonetim.Core.Istisnalar;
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

    /// <summary>
    /// Güncel borçları, gecikme bedeli verilen tarihe göre hesaplanmış olarak listeler. Borçların geçmişteki
    /// hali saklanmadığı için bugünden önceki bir tarih kabul edilmez.
    /// </summary>
    public IRapor BorcluListesiOlustur(DateTime tarih)
    {
        if (tarih.Date < DateTime.Today)
            throw new IsKuraliIstisnasi("Borçlu listesi bugünden önceki bir tarih için hazırlanamaz.");
        return new BorcluDairelerRaporu(_ayarlar.Getir(), tarih, _aidatServisi.BorcluDaireler(tarih));
    }
}
