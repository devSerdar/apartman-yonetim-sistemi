using ApartmanYonetim.Core.Arayuzler;
using ApartmanYonetim.Core.Varliklar;
using Microsoft.Data.Sqlite;

namespace ApartmanYonetim.Core.Veri;

/// <summary>
/// Ortak okuma ve ekleme işlemlerini bir kez yazan soyut sınıf. Alt sınıflar yalnızca tablo adını,
/// sorguyu ve satır-nesne dönüşümünü verir (Template Method deseni).
/// </summary>
public abstract class SqliteEklemeliRepository<T> : IEklemeliRepository<T> where T : Varlik
{
    protected Veritabani Vt { get; }

    protected SqliteEklemeliRepository(Veritabani veritabani)
    {
        Vt = veritabani;
    }

    protected abstract string Tablo { get; }

    /// <summary>Ana tablonun "t" takma adıyla okunduğu SELECT cümlesi; gerekirse JOIN içerir.</summary>
    protected virtual string SecimSorgusu => $"SELECT t.* FROM {Tablo} t";

    protected virtual string Siralama => "t.Id";

    /// <summary>Okunan satırdan nesne üretir.</summary>
    protected abstract T Donustur(SqliteDataReader okuyucu);

    /// <summary>INSERT ve UPDATE için kolon adı - değer eşleşmeleri.</summary>
    protected abstract Dictionary<string, object?> KolonDegerleri(T varlik);

    public T? Getir(int id) => Sorgula("t.Id = $id", new() { ["id"] = id }).SingleOrDefault();

    public List<T> TumunuGetir() => Sorgula();

    public virtual void Ekle(T varlik)
    {
        Dictionary<string, object?> degerler = KolonDegerleri(varlik);
        string kolonlar = string.Join(", ", degerler.Keys);
        string parametreler = string.Join(", ", degerler.Keys.Select(k => "$" + k));

        object? id = Vt.TekDeger(
            $"INSERT INTO {Tablo} ({kolonlar}) VALUES ({parametreler}); SELECT last_insert_rowid();", degerler);
        varlik.Id = Convert.ToInt32(id);
    }

    /// <summary>Koşula uyan satırları nesne listesi olarak döndürür. Değerler her zaman parametreyle geçilir.</summary>
    protected virtual List<T> Sorgula(string? kosul = null, Dictionary<string, object?>? parametreler = null)
    {
        string sql = SecimSorgusu;
        if (kosul is not null)
            sql += $" WHERE {kosul}";
        sql += $" ORDER BY {Siralama}";

        var sonuc = new List<T>();
        using SqliteCommand komut = Vt.KomutOlustur(sql, parametreler);
        using SqliteDataReader okuyucu = komut.ExecuteReader();
        while (okuyucu.Read())
        {
            T varlik = Donustur(okuyucu);
            varlik.Id = okuyucu.Sayi("Id");
            sonuc.Add(varlik);
        }
        return sonuc;
    }
}
