using ApartmanYonetim.Core.Varliklar;
using Microsoft.Data.Sqlite;

namespace ApartmanYonetim.Core.Veri;

public class GiderRepository : SqliteRepository<Gider>
{
    public GiderRepository(Veritabani veritabani) : base(veritabani) { }

    protected override string Tablo => "Giderler";
    protected override string Siralama => "t.Tarih DESC, t.Id DESC";

    protected override Gider Donustur(SqliteDataReader o)
    {
        var gider = new Gider
        {
            Kategori = (GiderKategorisi)o.Sayi("Kategori"),
            Tarih = o.Tarih("Tarih"),
            Aciklama = o.Metin("Aciklama")
        };
        gider.TutarBelirle(o.Para("TutarKurus"));
        return gider;
    }

    protected override Dictionary<string, object?> KolonDegerleri(Gider g) => new()
    {
        ["Kategori"] = (int)g.Kategori,
        ["Tarih"] = g.Tarih.TarihMetni(),
        ["TutarKurus"] = g.Tutar.KurusaCevir(),
        ["Aciklama"] = g.Aciklama
    };
}
