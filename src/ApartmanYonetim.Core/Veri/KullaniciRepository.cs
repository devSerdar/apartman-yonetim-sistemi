using ApartmanYonetim.Core.Arayuzler;
using ApartmanYonetim.Core.Varliklar;
using Microsoft.Data.Sqlite;

namespace ApartmanYonetim.Core.Veri;

/// <summary>Rol kolonuna göre YoneticiKullanici veya SakinKullanici nesnesi üretir.</summary>
public class KullaniciRepository : SqliteRepository<Kullanici>, IKullaniciRepository
{
    public KullaniciRepository(Veritabani veritabani) : base(veritabani) { }

    protected override string Tablo => "Kullanicilar";
    protected override string SecimSorgusu => """
        SELECT t.*, s.Ad || ' ' || s.Soyad AS SakinAdi
        FROM Kullanicilar t
        LEFT JOIN Sakinler s ON s.Id = t.SakinId
        """;
    protected override string Siralama => "t.Rol, t.KullaniciAdi";

    public Kullanici? AdaGoreGetir(string kullaniciAdi)
        => Sorgula("t.KullaniciAdi = $ad", new() { ["ad"] = kullaniciAdi.Trim().ToLowerInvariant() })
            .SingleOrDefault();

    protected override Kullanici Donustur(SqliteDataReader o)
    {
        Kullanici kullanici = (KullaniciRolu)o.Sayi("Rol") == KullaniciRolu.Yonetici
            ? new YoneticiKullanici()
            : new SakinKullanici { SakinId = o.Sayi("SakinId"), SakinAdi = o.Metin("SakinAdi") };

        kullanici.KullaniciAdi = o.Metin("KullaniciAdi");
        kullanici.Aktif = o.Sayi("Aktif") == 1;
        kullanici.ParolaBilgisiYukle(o.Metin("ParolaHash"), o.Metin("ParolaTuzu"));
        return kullanici;
    }

    protected override Dictionary<string, object?> KolonDegerleri(Kullanici k) => new()
    {
        ["KullaniciAdi"] = k.KullaniciAdi,
        ["ParolaHash"] = k.ParolaHash,
        ["ParolaTuzu"] = k.ParolaTuzu,
        ["Rol"] = (int)k.Rol,
        ["SakinId"] = (k as SakinKullanici)?.SakinId,
        ["Aktif"] = k.Aktif ? 1 : 0
    };
}
