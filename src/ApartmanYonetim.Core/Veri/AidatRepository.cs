using ApartmanYonetim.Core.Arayuzler;
using ApartmanYonetim.Core.Varliklar;
using Microsoft.Data.Sqlite;

namespace ApartmanYonetim.Core.Veri;

public class AidatRepository : SqliteRepository<Aidat>, IAidatRepository
{
    public AidatRepository(Veritabani veritabani) : base(veritabani) { }

    protected override string Tablo => "Aidatlar";
    protected override string SecimSorgusu => """
        SELECT t.*, d.BlokId, b.Ad || ' - ' || d.No AS DaireEtiketi, s.Ad || ' ' || s.Soyad AS SakinAdi
        FROM Aidatlar t
        JOIN Daireler d ON d.Id = t.DaireId
        JOIN Bloklar b ON b.Id = d.BlokId
        JOIN Sakinler s ON s.Id = t.SakinId
        """;
    protected override string Siralama => "t.Donem DESC, b.Ad, d.No";

    public List<Aidat> DonemeGoreGetir(Donem donem)
        => Sorgula("t.Donem = $donem", new() { ["donem"] = donem.Kod });

    public List<Aidat> DaireyeGoreGetir(int daireId)
        => Sorgula("t.DaireId = $daire", new() { ["daire"] = daireId });

    public List<Aidat> SakineGoreGetir(int sakinId)
        => Sorgula("t.SakinId = $sakin", new() { ["sakin"] = sakinId });

    protected override Aidat Donustur(SqliteDataReader o)
    {
        var aidat = new Aidat(o.Sayi("DaireId"), o.Sayi("SakinId"), Donem.KoddanOlustur(o.Metin("Donem")),
            o.Para("TutarKurus"), o.Tarih("SonOdemeTarihi"))
        {
            BlokId = o.Sayi("BlokId"),
            DaireEtiketi = o.Metin("DaireEtiketi"),
            SakinAdi = o.Metin("SakinAdi")
        };
        aidat.OdemeBilgisiYukle(o.Para("OdenenAnaparaKurus"), o.Para("DevredenGecikmeKurus"),
            o.TarihVeyaNull("SonIslemTarihi"));
        return aidat;
    }

    protected override Dictionary<string, object?> KolonDegerleri(Aidat a) => new()
    {
        ["DaireId"] = a.DaireId,
        ["SakinId"] = a.SakinId,
        ["Donem"] = a.Donem.Kod,
        ["TutarKurus"] = a.Tutar.KurusaCevir(),
        ["SonOdemeTarihi"] = a.SonOdemeTarihi.TarihMetni(),
        ["OdenenAnaparaKurus"] = a.OdenenAnapara.KurusaCevir(),
        ["DevredenGecikmeKurus"] = a.DevredenGecikme.KurusaCevir(),
        ["SonIslemTarihi"] = a.SonIslemTarihi?.TarihMetni()
    };
}
