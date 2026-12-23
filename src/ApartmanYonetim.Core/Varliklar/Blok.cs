using ApartmanYonetim.Core.Yardimcilar;

namespace ApartmanYonetim.Core.Varliklar;

/// <summary>Apartmandaki bir blok.</summary>
public class Blok : Varlik
{
    private string _ad = string.Empty;
    private int _katSayisi = 1;
    private string _aciklama = string.Empty;

    public string Ad
    {
        get => _ad;
        set => _ad = Dogrulama.ZorunluMetin(value, "Blok adı", 30);
    }

    public int KatSayisi
    {
        get => _katSayisi;
        set => _katSayisi = Dogrulama.Aralik(value, 1, 60, "Kat sayısı");
    }

    public string Aciklama
    {
        get => _aciklama;
        set => _aciklama = Dogrulama.IstegeBagliMetin(value, "Açıklama", 200);
    }

    public override string ToString() => Ad;
}
