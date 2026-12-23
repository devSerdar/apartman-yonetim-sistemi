using ApartmanYonetim.Core.Arayuzler;
using ApartmanYonetim.Core.Istisnalar;
using ApartmanYonetim.Core.Varliklar;

namespace ApartmanYonetim.Core.Servisler;

/// <summary>Gider kayıtları.</summary>
public class GiderServisi
{
    private readonly IRepository<Gider> _giderler;

    public GiderServisi(IRepository<Gider> giderler)
    {
        _giderler = giderler;
    }

    public List<Gider> Listele(Donem? donem = null, GiderKategorisi? kategori = null)
        => _giderler.TumunuGetir()
            .Where(g => donem is null || Donem.TarihtenOlustur(g.Tarih) == donem)
            .Where(g => kategori is null || g.Kategori == kategori)
            .ToList();

    /// <summary>Gider girilmiş aylar, en yenisi başta.</summary>
    public List<Donem> DonemleriListele()
        => _giderler.TumunuGetir().Select(g => Donem.TarihtenOlustur(g.Tarih)).Distinct().OrderDescending().ToList();

    public void Kaydet(Gider gider)
    {
        if (gider.Tarih > DateTime.Today)
            throw new IsKuraliIstisnasi("Gider tarihi bugünden sonra olamaz.");
        if (gider.YeniMi)
            _giderler.Ekle(gider);
        else
            _giderler.Guncelle(gider);
    }

    public void Sil(int id) => _giderler.Sil(id);
}
