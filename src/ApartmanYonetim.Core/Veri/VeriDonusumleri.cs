using System.Globalization;
using Microsoft.Data.Sqlite;

namespace ApartmanYonetim.Core.Veri;

/// <summary>C# tipleri ile SQLite'ta saklanan değerler arasındaki dönüşümler (uzantı metotları).</summary>
internal static class VeriDonusumleri
{
    private const string TarihBicimi = "yyyy-MM-dd";
    private const string ZamanBicimi = "yyyy-MM-dd HH:mm:ss";

    // Yazma yönü
    public static long KurusaCevir(this decimal tutar) => (long)Math.Round(tutar * 100m, MidpointRounding.AwayFromZero);
    public static string TarihMetni(this DateTime tarih) => tarih.ToString(TarihBicimi, CultureInfo.InvariantCulture);
    public static string ZamanMetni(this DateTime zaman) => zaman.ToString(ZamanBicimi, CultureInfo.InvariantCulture);

    // Okuma yönü
    public static int Sayi(this SqliteDataReader okuyucu, string kolon) => okuyucu.GetInt32(okuyucu.GetOrdinal(kolon));

    public static decimal Para(this SqliteDataReader okuyucu, string kolon)
        => okuyucu.GetInt64(okuyucu.GetOrdinal(kolon)) / 100m;

    public static string Metin(this SqliteDataReader okuyucu, string kolon)
    {
        int sira = okuyucu.GetOrdinal(kolon);
        return okuyucu.IsDBNull(sira) ? string.Empty : okuyucu.GetString(sira);
    }

    public static DateTime Tarih(this SqliteDataReader okuyucu, string kolon)
        => DateTime.Parse(okuyucu.Metin(kolon), CultureInfo.InvariantCulture);

    public static DateTime? TarihVeyaNull(this SqliteDataReader okuyucu, string kolon)
        => okuyucu.IsDBNull(okuyucu.GetOrdinal(kolon)) ? null : okuyucu.Tarih(kolon);
}
