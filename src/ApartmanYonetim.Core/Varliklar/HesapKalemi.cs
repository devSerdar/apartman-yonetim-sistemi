using ApartmanYonetim.Core.Yardimcilar;

namespace ApartmanYonetim.Core.Varliklar;

/// <summary>Kasaya giren veya kasadan çıkan her hareketin soyut atası.</summary>
public abstract class HesapKalemi : Varlik
{
    private decimal _tutar;
    private DateTime _tarih = DateTime.Today;
    private string _aciklama = string.Empty;

    public decimal Tutar
    {
        get => _tutar;
        protected set => _tutar = Dogrulama.PozitifTutar(value, "Tutar");
    }

    /// <summary>Hareketler aylara göre raporlandığı için bir <see cref="Donem"/> karşılığı olmalıdır.</summary>
    public DateTime Tarih
    {
        get => _tarih;
        set => _tarih = Dogrulama.TarihAraligi(value, Donem.EnErkenTarih, Donem.EnGecTarih, "Tarih");
    }

    public string Aciklama
    {
        get => _aciklama;
        set => _aciklama = Dogrulama.IstegeBagliMetin(value, "Açıklama", 200);
    }

    /// <summary>Kasa bakiyesine etkisi: gelirde artı, giderde eksi.</summary>
    public abstract decimal BakiyeEtkisi { get; }

    /// <summary>Raporlarda görünen kısa tanım.</summary>
    public abstract string Baslik { get; }

    public override string ToString() => $"{Bicim.Tarih(Tarih)} {Baslik}: {Bicim.Para(BakiyeEtkisi)}";
}
