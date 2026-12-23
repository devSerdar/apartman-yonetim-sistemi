using ApartmanYonetim.Core.Yardimcilar;

namespace ApartmanYonetim.Core.Varliklar;

/// <summary>Yöneticinin sakinlere yayınladığı duyuru.</summary>
public class Duyuru : Varlik
{
    private string _baslik = string.Empty;
    private string _icerik = string.Empty;

    public string Baslik
    {
        get => _baslik;
        set => _baslik = Dogrulama.ZorunluMetin(value, "Başlık", 100);
    }

    public string Icerik
    {
        get => _icerik;
        set => _icerik = Dogrulama.ZorunluMetin(value, "İçerik", 2000);
    }

    public DateTime Tarih { get; set; } = DateTime.Now;
    public bool Onemli { get; set; }

    public string OnemAdi => Onemli ? "Önemli" : "Normal";
}
