using ApartmanYonetim.Core.Arayuzler;
using ApartmanYonetim.Core.Varliklar;
using Microsoft.Data.Sqlite;

namespace ApartmanYonetim.Core.Veri;

/// <summary>Tek satırlık Ayarlar tablosunu okur ve yazar.</summary>
public class AyarRepository : IAyarRepository
{
    private readonly Veritabani _vt;

    public AyarRepository(Veritabani veritabani)
    {
        _vt = veritabani;
    }

    public ApartmanAyari Getir()
    {
        using SqliteCommand komut = _vt.KomutOlustur("SELECT * FROM Ayarlar WHERE Id = 1");
        using SqliteDataReader o = komut.ExecuteReader();
        if (!o.Read())
            return new ApartmanAyari(); // Henüz kaydedilmediyse varsayılan değerler geçerlidir.

        return new ApartmanAyari
        {
            Id = 1,
            ApartmanAdi = o.Metin("ApartmanAdi"),
            Adres = o.Metin("Adres"),
            AylikAidat = o.Para("AylikAidatKurus"),
            SonOdemeGunu = o.Sayi("SonOdemeGunu"),
            AylikGecikmeOrani = o.GetDecimal(o.GetOrdinal("AylikGecikmeOrani"))
        };
    }

    public void Kaydet(ApartmanAyari ayar)
    {
        _vt.Calistir("""
            INSERT INTO Ayarlar (Id, ApartmanAdi, Adres, AylikAidatKurus, SonOdemeGunu, AylikGecikmeOrani)
            VALUES (1, $ad, $adres, $aidat, $gun, $oran)
            ON CONFLICT (Id) DO UPDATE SET
                ApartmanAdi = $ad, Adres = $adres, AylikAidatKurus = $aidat,
                SonOdemeGunu = $gun, AylikGecikmeOrani = $oran
            """,
            new Dictionary<string, object?>
            {
                ["ad"] = ayar.ApartmanAdi,
                ["adres"] = ayar.Adres,
                ["aidat"] = ayar.AylikAidat.KurusaCevir(),
                ["gun"] = ayar.SonOdemeGunu,
                ["oran"] = (double)ayar.AylikGecikmeOrani
            });
        ayar.Id = 1;
    }
}
