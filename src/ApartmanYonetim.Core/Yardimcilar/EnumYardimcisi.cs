using System.ComponentModel;
using System.Reflection;

namespace ApartmanYonetim.Core.Yardimcilar;

/// <summary>Enum değerlerinin [Description] ile verilen Türkçe karşılıklarını okur.</summary>
public static class EnumYardimcisi
{
    public static string Aciklama(this Enum deger)
    {
        FieldInfo? alan = deger.GetType().GetField(deger.ToString());
        return alan?.GetCustomAttribute<DescriptionAttribute>()?.Description ?? deger.ToString();
    }

    /// <summary>ComboBox gibi listelere bağlanacak seçenekleri üretir.</summary>
    public static List<Secenek<T>> Secenekler<T>() where T : struct, Enum
        => Enum.GetValues<T>().Select(d => new Secenek<T>(d, d.Aciklama())).ToList();
}

/// <summary>Listelerde gösterilen metin ile arkasındaki değeri birlikte taşır.</summary>
public record Secenek<T>(T Deger, string Metin)
{
    public override string ToString() => Metin;
}
