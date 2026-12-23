using ApartmanYonetim.Core.Arayuzler;
using ApartmanYonetim.Core.Varliklar;
using Microsoft.Data.Sqlite;

namespace ApartmanYonetim.Core.Veri;

/// <summary>Ev sahibi ve kiracıları tek tabloda saklar; hangi sınıfın üretileceğine Tip kolonu karar verir.</summary>
public class SakinRepository : SqliteRepository<Sakin>, ISakinRepository
{
    public SakinRepository(Veritabani veritabani) : base(veritabani) { }

    protected override string Tablo => "Sakinler";
    protected override string SecimSorgusu => """
        SELECT t.*, b.Ad || ' - ' || d.No AS DaireEtiketi
        FROM Sakinler t
        JOIN Daireler d ON d.Id = t.DaireId
        JOIN Bloklar b ON b.Id = d.BlokId
        """;
    protected override string Siralama => "b.Ad, d.No, t.Tip";

    public List<Sakin> AktifleriGetir() => Sorgula("t.CikisTarihi IS NULL");

    public List<Sakin> DaireyeGoreGetir(int daireId)
        => Sorgula("t.DaireId = $daire", new() { ["daire"] = daireId });

    protected override Sakin Donustur(SqliteDataReader o)
    {
        Sakin sakin = (SakinTipi)o.Sayi("Tip") == SakinTipi.EvSahibi
            ? new EvSahibi { TapuNo = o.Metin("TapuNo") }
            : new Kiraci { SozlesmeBitisTarihi = o.TarihVeyaNull("SozlesmeBitisTarihi") };

        sakin.DaireId = o.Sayi("DaireId");
        sakin.DaireEtiketi = o.Metin("DaireEtiketi");
        sakin.Ad = o.Metin("Ad");
        sakin.Soyad = o.Metin("Soyad");
        sakin.Telefon = o.Metin("Telefon");
        sakin.Eposta = o.Metin("Eposta");
        sakin.GirisTarihi = o.Tarih("GirisTarihi");
        if (o.TarihVeyaNull("CikisTarihi") is DateTime cikis)
            sakin.CikisYap(cikis);
        return sakin;
    }

    protected override Dictionary<string, object?> KolonDegerleri(Sakin s) => new()
    {
        ["DaireId"] = s.DaireId,
        ["Tip"] = (int)s.Tip,
        ["Ad"] = s.Ad,
        ["Soyad"] = s.Soyad,
        ["Telefon"] = s.Telefon,
        ["Eposta"] = s.Eposta,
        ["GirisTarihi"] = s.GirisTarihi.TarihMetni(),
        ["CikisTarihi"] = s.CikisTarihi?.TarihMetni(),
        // Alt sınıfa özel kolonlar diğer tipte boş kalır.
        ["TapuNo"] = (s as EvSahibi)?.TapuNo,
        ["SozlesmeBitisTarihi"] = (s as Kiraci)?.SozlesmeBitisTarihi?.TarihMetni()
    };
}
