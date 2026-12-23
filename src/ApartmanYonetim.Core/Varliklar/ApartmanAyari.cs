using ApartmanYonetim.Core.Istisnalar;
using ApartmanYonetim.Core.Yardimcilar;

namespace ApartmanYonetim.Core.Varliklar;

/// <summary>Apartman bilgileri ile aidat kuralları. Veritabanında tek satır olarak tutulur.</summary>
public class ApartmanAyari : Varlik
{
    private string _apartmanAdi = "Apartman";
    private string _adres = string.Empty;
    private decimal _aylikAidat = 1000m;
    private int _sonOdemeGunu = 15;
    private decimal _aylikGecikmeOrani = 5m;

    public string ApartmanAdi
    {
        get => _apartmanAdi;
        set => _apartmanAdi = Dogrulama.ZorunluMetin(value, "Apartman adı");
    }

    public string Adres
    {
        get => _adres;
        set => _adres = Dogrulama.IstegeBagliMetin(value, "Adres", 200);
    }

    public decimal AylikAidat
    {
        get => _aylikAidat;
        set => _aylikAidat = Dogrulama.PozitifTutar(value, "Aylık aidat");
    }

    /// <summary>Aidatın ayın kaçına kadar ödenebileceği. Her ayda bulunması için en fazla 28.</summary>
    public int SonOdemeGunu
    {
        get => _sonOdemeGunu;
        set => _sonOdemeGunu = Dogrulama.Aralik(value, 1, 28, "Son ödeme günü");
    }

    /// <summary>Aylık gecikme tazminatı yüzdesi (5 = %5).</summary>
    public decimal AylikGecikmeOrani
    {
        get => _aylikGecikmeOrani;
        set
        {
            if (value < 0 || value > 5)
                throw new DogrulamaIstisnasi("Gecikme oranı", "Aylık gecikme oranı %0 ile %5 arasında olmalıdır.");
            _aylikGecikmeOrani = value;
        }
    }
}
