using ApartmanYonetim.Core.Arayuzler;
using ApartmanYonetim.Core.Varliklar;

namespace ApartmanYonetim.Core.Veri;

/// <summary>Okuma ve eklemeye ek olarak güncelleme ve silme işlemlerini de sunan soyut sınıf.</summary>
public abstract class SqliteRepository<T> : SqliteEklemeliRepository<T>, IRepository<T> where T : Varlik
{
    protected SqliteRepository(Veritabani veritabani) : base(veritabani) { }

    public void Guncelle(T varlik)
    {
        Dictionary<string, object?> degerler = KolonDegerleri(varlik);
        string atamalar = string.Join(", ", degerler.Keys.Select(k => $"{k} = ${k}"));
        degerler["Id"] = varlik.Id;
        Vt.Calistir($"UPDATE {Tablo} SET {atamalar} WHERE Id = $Id", degerler);
    }

    public void Sil(int id)
        => Vt.Calistir($"DELETE FROM {Tablo} WHERE Id = $id", new Dictionary<string, object?> { ["id"] = id });
}
