using System.Globalization;

namespace ApartmanYonetim.Core.Yardimcilar;

/// <summary>Para ve tarihlerin her yerde aynı Türkçe biçimde gösterilmesini sağlar.</summary>
public static class Bicim
{
    public static readonly CultureInfo Turkce = CultureInfo.GetCultureInfo("tr-TR");

    public static string Para(decimal tutar) => tutar.ToString("#,##0.00", Turkce) + " ₺";

    public static string Tarih(DateTime tarih) => tarih.ToString("dd.MM.yyyy", Turkce);
}
