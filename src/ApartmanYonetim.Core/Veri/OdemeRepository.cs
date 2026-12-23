using ApartmanYonetim.Core.Arayuzler;
using ApartmanYonetim.Core.Varliklar;
using Microsoft.Data.Sqlite;

namespace ApartmanYonetim.Core.Veri;

/// <summary>Makbuzları kalemleriyle birlikte okur ve yazar.</summary>
public class OdemeRepository : SqliteRepository<Odeme>, IOdemeRepository
{
    public OdemeRepository(Veritabani veritabani) : base(veritabani) { }

    protected override string Tablo => "Odemeler";
    protected override string SecimSorgusu => """
        SELECT t.*, b.Ad || ' - ' || d.No AS DaireEtiketi, s.Ad || ' ' || s.Soyad AS SakinAdi
        FROM Odemeler t
        JOIN Daireler d ON d.Id = t.DaireId
        JOIN Bloklar b ON b.Id = d.BlokId
        JOIN Sakinler s ON s.Id = t.SakinId
        """;
    protected override string Siralama => "t.Tarih DESC, t.Id DESC";

    public List<Odeme> SakineGoreGetir(int sakinId)
        => Sorgula("t.SakinId = $sakin", new() { ["sakin"] = sakinId });

    /// <summary>"2026-00042" biçiminde, yıl içinde artan makbuz numarası üretir.</summary>
    public string SonrakiMakbuzNo(int yil)
    {
        object? sonNo = Vt.TekDeger("SELECT MAX(CAST(substr(MakbuzNo, 6) AS INTEGER)) FROM Odemeler WHERE MakbuzNo LIKE $yil",
            new Dictionary<string, object?> { ["yil"] = $"{yil}-%" });
        long sira = sonNo is long no ? no + 1 : 1;
        return $"{yil}-{sira:00000}";
    }

    /// <summary>Makbuz ile kalemlerini tek transaction içinde ekler.</summary>
    public override void Ekle(Odeme odeme) => Vt.IslemYap(() =>
    {
        base.Ekle(odeme);
        foreach (OdemeKalemi kalem in odeme.Kalemler)
        {
            object? id = Vt.TekDeger("""
                INSERT INTO OdemeKalemleri (OdemeId, AidatId, AnaparaPayiKurus, GecikmePayiKurus)
                VALUES ($odeme, $aidat, $anapara, $gecikme);
                SELECT last_insert_rowid();
                """,
                new Dictionary<string, object?>
                {
                    ["odeme"] = odeme.Id,
                    ["aidat"] = kalem.AidatId,
                    ["anapara"] = kalem.AnaparaPayi.KurusaCevir(),
                    ["gecikme"] = kalem.GecikmePayi.KurusaCevir()
                });
            kalem.Id = Convert.ToInt32(id);
        }
    });

    /// <summary>Kesilmiş makbuz değiştirilemez.</summary>
    public override void Guncelle(Odeme odeme)
        => throw new NotSupportedException("Kesilmiş bir makbuz değiştirilemez.");

    protected override List<Odeme> Sorgula(string? kosul = null, Dictionary<string, object?>? parametreler = null)
    {
        List<Odeme> odemeler = base.Sorgula(kosul, parametreler);
        KalemleriYukle(odemeler.ToDictionary(o => o.Id));
        return odemeler;
    }

    private void KalemleriYukle(Dictionary<int, Odeme> odemeler)
    {
        if (odemeler.Count == 0)
            return;

        // Tek makbuz istendiyse yalnızca onun kalemleri, aksi halde hepsi tek sorguda okunur.
        string sql = "SELECT k.*, a.Donem FROM OdemeKalemleri k JOIN Aidatlar a ON a.Id = k.AidatId";
        var parametreler = new Dictionary<string, object?>();
        if (odemeler.Count == 1)
        {
            sql += " WHERE k.OdemeId = $odeme";
            parametreler["odeme"] = odemeler.Keys.First();
        }

        using SqliteCommand komut = Vt.KomutOlustur(sql + " ORDER BY a.Donem", parametreler);
        using SqliteDataReader o = komut.ExecuteReader();
        while (o.Read())
        {
            if (odemeler.TryGetValue(o.Sayi("OdemeId"), out Odeme? odeme))
            {
                odeme.KalemEkle(new OdemeKalemi(o.Sayi("AidatId"), Donem.KoddanOlustur(o.Metin("Donem")),
                    o.Para("AnaparaPayiKurus"), o.Para("GecikmePayiKurus")) { Id = o.Sayi("Id") });
            }
        }
    }

    protected override Odeme Donustur(SqliteDataReader o) =>
        new(o.Sayi("DaireId"), o.Sayi("SakinId"), o.Tarih("Tarih"), (OdemeYontemi)o.Sayi("Yontem"))
        {
            MakbuzNo = o.Metin("MakbuzNo"),
            Aciklama = o.Metin("Aciklama"),
            DaireEtiketi = o.Metin("DaireEtiketi"),
            SakinAdi = o.Metin("SakinAdi")
        };

    protected override Dictionary<string, object?> KolonDegerleri(Odeme o) => new()
    {
        ["MakbuzNo"] = o.MakbuzNo,
        ["DaireId"] = o.DaireId,
        ["SakinId"] = o.SakinId,
        ["Tarih"] = o.Tarih.TarihMetni(),
        ["Yontem"] = (int)o.Yontem,
        ["Aciklama"] = o.Aciklama
    };
}
