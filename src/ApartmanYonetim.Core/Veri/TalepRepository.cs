using ApartmanYonetim.Core.Arayuzler;
using ApartmanYonetim.Core.Varliklar;
using Microsoft.Data.Sqlite;

namespace ApartmanYonetim.Core.Veri;

public class TalepRepository : SqliteRepository<Talep>, ITalepRepository
{
    public TalepRepository(Veritabani veritabani) : base(veritabani) { }

    protected override string Tablo => "Talepler";
    protected override string SecimSorgusu => """
        SELECT t.*, s.Ad || ' ' || s.Soyad AS SakinAdi, b.Ad || ' - ' || d.No AS DaireEtiketi
        FROM Talepler t
        JOIN Sakinler s ON s.Id = t.SakinId
        JOIN Daireler d ON d.Id = s.DaireId
        JOIN Bloklar b ON b.Id = d.BlokId
        """;
    protected override string Siralama => "t.Tarih DESC, t.Id DESC";

    public List<Talep> SakineGoreGetir(int sakinId)
        => Sorgula("t.SakinId = $sakin", new() { ["sakin"] = sakinId });

    protected override Talep Donustur(SqliteDataReader o)
    {
        var talep = new Talep
        {
            SakinId = o.Sayi("SakinId"),
            Tur = (TalepTuru)o.Sayi("Tur"),
            Baslik = o.Metin("Baslik"),
            Aciklama = o.Metin("Aciklama"),
            Tarih = o.Tarih("Tarih"),
            SakinAdi = o.Metin("SakinAdi"),
            DaireEtiketi = o.Metin("DaireEtiketi")
        };
        talep.DurumYukle((TalepDurumu)o.Sayi("Durum"), o.Metin("Yanit"), o.TarihVeyaNull("YanitTarihi"));
        return talep;
    }

    protected override Dictionary<string, object?> KolonDegerleri(Talep t) => new()
    {
        ["SakinId"] = t.SakinId,
        ["Tur"] = (int)t.Tur,
        ["Baslik"] = t.Baslik,
        ["Aciklama"] = t.Aciklama,
        ["Tarih"] = t.Tarih.ZamanMetni(),
        ["Durum"] = (int)t.Durum,
        ["Yanit"] = t.Yanit,
        ["YanitTarihi"] = t.YanitTarihi?.ZamanMetni()
    };
}
