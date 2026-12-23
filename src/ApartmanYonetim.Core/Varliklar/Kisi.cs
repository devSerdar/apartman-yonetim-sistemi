using ApartmanYonetim.Core.Yardimcilar;

namespace ApartmanYonetim.Core.Varliklar;

/// <summary>Kişilerin ortak bilgilerini tutan soyut sınıf. Doğrudan nesnesi oluşturulamaz.</summary>
public abstract class Kisi : Varlik
{
    private string _ad = string.Empty;
    private string _soyad = string.Empty;
    private string _telefon = string.Empty;
    private string _eposta = string.Empty;

    public string Ad
    {
        get => _ad;
        set => _ad = Dogrulama.ZorunluMetin(value, "Ad", 50);
    }

    public string Soyad
    {
        get => _soyad;
        set => _soyad = Dogrulama.ZorunluMetin(value, "Soyad", 50);
    }

    public string Telefon
    {
        get => _telefon;
        set => _telefon = Dogrulama.Telefon(value);
    }

    public string Eposta
    {
        get => _eposta;
        set => _eposta = Dogrulama.Eposta(value);
    }

    public string AdSoyad => $"{Ad} {Soyad}";

    /// <summary>Kişinin apartmandaki unvanı; her alt sınıf kendisi belirler.</summary>
    public abstract string Unvan { get; }

    public override string ToString() => $"{AdSoyad} ({Unvan})";
}
