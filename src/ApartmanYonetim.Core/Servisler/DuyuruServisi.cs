using ApartmanYonetim.Core.Arayuzler;
using ApartmanYonetim.Core.Varliklar;

namespace ApartmanYonetim.Core.Servisler;

/// <summary>Duyuru işlemleri.</summary>
public class DuyuruServisi
{
    private readonly IRepository<Duyuru> _duyurular;

    public DuyuruServisi(IRepository<Duyuru> duyurular)
    {
        _duyurular = duyurular;
    }

    /// <summary>Duyuruları en yeniden eskiye doğru getirir.</summary>
    public List<Duyuru> Listele() => _duyurular.TumunuGetir();

    public void Kaydet(Duyuru duyuru)
    {
        if (duyuru.YeniMi)
            _duyurular.Ekle(duyuru);
        else
            _duyurular.Guncelle(duyuru);
    }

    public void Sil(int id) => _duyurular.Sil(id);
}
