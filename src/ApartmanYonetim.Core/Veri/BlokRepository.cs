using ApartmanYonetim.Core.Varliklar;
using Microsoft.Data.Sqlite;

namespace ApartmanYonetim.Core.Veri;

public class BlokRepository : SqliteRepository<Blok>
{
    public BlokRepository(Veritabani veritabani) : base(veritabani) { }

    protected override string Tablo => "Bloklar";
    protected override string Siralama => "t.Ad";

    protected override Blok Donustur(SqliteDataReader o) => new()
    {
        Ad = o.Metin("Ad"),
        KatSayisi = o.Sayi("KatSayisi"),
        Aciklama = o.Metin("Aciklama")
    };

    protected override Dictionary<string, object?> KolonDegerleri(Blok b) => new()
    {
        ["Ad"] = b.Ad,
        ["KatSayisi"] = b.KatSayisi,
        ["Aciklama"] = b.Aciklama
    };
}
