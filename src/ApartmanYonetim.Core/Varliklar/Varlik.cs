namespace ApartmanYonetim.Core.Varliklar;

/// <summary>Veritabanında satırı olan tüm nesnelerin ortak atası.</summary>
public abstract class Varlik
{
    /// <summary>Birincil anahtar. Yalnızca veri erişim katmanı atayabilir (internal set).</summary>
    public int Id { get; internal set; }

    /// <summary>Kayıt henüz veritabanına eklenmediyse true.</summary>
    public bool YeniMi => Id == 0;
}
