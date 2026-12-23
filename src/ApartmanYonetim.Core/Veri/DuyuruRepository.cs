using ApartmanYonetim.Core.Varliklar;
using Microsoft.Data.Sqlite;

namespace ApartmanYonetim.Core.Veri;

public class DuyuruRepository : SqliteRepository<Duyuru>
{
    public DuyuruRepository(Veritabani veritabani) : base(veritabani) { }

    protected override string Tablo => "Duyurular";
    protected override string Siralama => "t.Tarih DESC, t.Id DESC";

    protected override Duyuru Donustur(SqliteDataReader o) => new()
    {
        Baslik = o.Metin("Baslik"),
        Icerik = o.Metin("Icerik"),
        Tarih = o.Tarih("Tarih"),
        Onemli = o.Sayi("Onemli") == 1
    };

    protected override Dictionary<string, object?> KolonDegerleri(Duyuru d) => new()
    {
        ["Baslik"] = d.Baslik,
        ["Icerik"] = d.Icerik,
        ["Tarih"] = d.Tarih.ZamanMetni(),
        ["Onemli"] = d.Onemli ? 1 : 0
    };
}
