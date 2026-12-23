using ApartmanYonetim.Core.Arayuzler;
using ApartmanYonetim.Core.Istisnalar;
using ApartmanYonetim.Core.Varliklar;

namespace ApartmanYonetim.Core.Servisler;

/// <summary>Arıza / şikayet talepleri.</summary>
public class TalepServisi
{
    private readonly ITalepRepository _talepler;

    public TalepServisi(ITalepRepository talepler)
    {
        _talepler = talepler;
    }

    /// <summary>Sakin verilirse yalnızca onun taleplerini getirir.</summary>
    public List<Talep> Listele(int? sakinId = null, TalepDurumu? durum = null)
    {
        List<Talep> talepler = sakinId is int id ? _talepler.SakineGoreGetir(id) : _talepler.TumunuGetir();
        return durum is null ? talepler : talepler.Where(t => t.Durum == durum).ToList();
    }

    public void Olustur(Talep talep) => _talepler.Ekle(talep);

    /// <summary>Yöneticinin durumu değiştirip yanıt yazması.</summary>
    public void Yanitla(int talepId, TalepDurumu durum, string yanit, DateTime tarih)
    {
        Talep talep = _talepler.Getir(talepId) ?? throw new IsKuraliIstisnasi("Talep bulunamadı.");
        talep.Yanitla(durum, yanit, tarih);
        _talepler.Guncelle(talep);
    }
}
