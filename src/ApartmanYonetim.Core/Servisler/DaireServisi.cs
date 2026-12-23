using ApartmanYonetim.Core.Arayuzler;
using ApartmanYonetim.Core.Istisnalar;
using ApartmanYonetim.Core.Varliklar;

namespace ApartmanYonetim.Core.Servisler;

/// <summary>Blok ve daire işlemleri.</summary>
public class DaireServisi
{
    private readonly IRepository<Blok> _bloklar;
    private readonly IDaireRepository _daireler;
    private readonly ISakinRepository _sakinler;
    private readonly IAidatRepository _aidatlar;

    public DaireServisi(IRepository<Blok> bloklar, IDaireRepository daireler,
        ISakinRepository sakinler, IAidatRepository aidatlar)
    {
        _bloklar = bloklar;
        _daireler = daireler;
        _sakinler = sakinler;
        _aidatlar = aidatlar;
    }

    public List<Blok> BloklariListele() => _bloklar.TumunuGetir();

    /// <summary>Blok verilirse yalnızca o bloğun dairelerini getirir.</summary>
    public List<Daire> DaireleriListele(int? blokId = null)
        => blokId is int id ? _daireler.BlogaGoreGetir(id) : _daireler.TumunuGetir();

    public void BlokKaydet(Blok blok)
    {
        if (_bloklar.TumunuGetir().Any(b => b.Ad == blok.Ad && b.Id != blok.Id))
            throw new IsKuraliIstisnasi($"\"{blok.Ad}\" adında bir blok zaten var.");

        if (blok.YeniMi)
        {
            _bloklar.Ekle(blok);
            return;
        }
        if (_daireler.BlogaGoreGetir(blok.Id).Any(d => d.Kat > blok.KatSayisi))
            throw new IsKuraliIstisnasi("Bu blokta girilen kat sayısından daha üstte daire kayıtlı.");
        _bloklar.Guncelle(blok);
    }

    public void BlokSil(int blokId)
    {
        if (_daireler.BlogaGoreGetir(blokId).Count > 0)
            throw new IsKuraliIstisnasi("İçinde daire bulunan blok silinemez. Önce daireleri siliniz.");
        _bloklar.Sil(blokId);
    }

    public void DaireKaydet(Daire daire)
    {
        Blok blok = _bloklar.Getir(daire.BlokId) ?? throw new IsKuraliIstisnasi("Daire için bir blok seçiniz.");
        if (daire.Kat > blok.KatSayisi)
            throw new IsKuraliIstisnasi($"{blok.Ad} {blok.KatSayisi} katlıdır; daire katı bundan büyük olamaz.");
        if (_daireler.BlogaGoreGetir(blok.Id).Any(d => d.No == daire.No && d.Id != daire.Id))
            throw new IsKuraliIstisnasi($"{blok.Ad} içinde {daire.No} numaralı daire zaten var.");

        // "Dolu" bilgisi elle verilemez, dairede oturan olup olmadığına bakılır.
        bool oturanVar = !daire.YeniMi && _sakinler.DaireyeGoreGetir(daire.Id).Any(s => s.Aktif);
        if (oturanVar)
            daire.Durum = DaireDurumu.Dolu;
        else if (daire.Durum == DaireDurumu.Dolu)
            daire.Durum = DaireDurumu.Bos;

        if (daire.YeniMi)
            _daireler.Ekle(daire);
        else
            _daireler.Guncelle(daire);
    }

    public void DaireSil(int daireId)
    {
        if (_sakinler.DaireyeGoreGetir(daireId).Count > 0 || _aidatlar.DaireyeGoreGetir(daireId).Count > 0)
            throw new IsKuraliIstisnasi("Sakin veya aidat kaydı bulunan daire silinemez.");
        _daireler.Sil(daireId);
    }
}
