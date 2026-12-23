using ApartmanYonetim.Core.Istisnalar;
using ApartmanYonetim.Core.Yardimcilar;

namespace ApartmanYonetim.Core.Varliklar;

/// <summary>Bir aidat dönemini (yıl + ay) temsil eden değişmez değer tipi. Eşitlik record sayesinde değer bazlıdır.</summary>
public readonly record struct Donem : IComparable<Donem>
{
    private const int EnAzYil = 2000;
    private const int EnFazlaYil = 2100;

    /// <summary>Bir döneme karşılık gelebilecek ilk ve son gün; kayıt tarihleri bu aralıkta olmalıdır.</summary>
    public static readonly DateTime EnErkenTarih = new(EnAzYil, 1, 1);
    public static readonly DateTime EnGecTarih = new(EnFazlaYil, 12, 31);

    public int Yil { get; }
    public int Ay { get; }

    public Donem(int yil, int ay)
    {
        Yil = Dogrulama.Aralik(yil, EnAzYil, EnFazlaYil, "Yıl");
        Ay = Dogrulama.Aralik(ay, 1, 12, "Ay");
    }

    public DateTime IlkGun => new(Yil, Ay, 1);
    public DateTime SonGun => IlkGun.AddMonths(1).AddDays(-1);

    public Donem AyEkle(int ay) => TarihtenOlustur(IlkGun.AddMonths(ay));

    public static Donem TarihtenOlustur(DateTime tarih) => new(tarih.Year, tarih.Month);

    /// <summary>Veritabanında saklanan biçim: "2026-12".</summary>
    public string Kod => $"{Yil:0000}-{Ay:00}";

    public static Donem KoddanOlustur(string kod)
    {
        string[] parcalar = kod.Split('-');
        if (parcalar.Length != 2 || !int.TryParse(parcalar[0], out int yil) || !int.TryParse(parcalar[1], out int ay))
            throw new DogrulamaIstisnasi("Dönem", $"Geçersiz dönem kodu: {kod}");
        return new Donem(yil, ay);
    }

    public int CompareTo(Donem diger) => IlkGun.CompareTo(diger.IlkGun);

    // Operatör aşırı yükleme: dönemler doğrudan karşılaştırılabilir.
    public static bool operator <(Donem a, Donem b) => a.CompareTo(b) < 0;
    public static bool operator >(Donem a, Donem b) => a.CompareTo(b) > 0;
    public static bool operator <=(Donem a, Donem b) => a.CompareTo(b) <= 0;
    public static bool operator >=(Donem a, Donem b) => a.CompareTo(b) >= 0;

    public override string ToString() => IlkGun.ToString("MMMM yyyy", Bicim.Turkce);
}
