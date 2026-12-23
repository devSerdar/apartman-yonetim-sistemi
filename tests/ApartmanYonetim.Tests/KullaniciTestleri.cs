using ApartmanYonetim.Core.Istisnalar;
using ApartmanYonetim.Core.Varliklar;
using ApartmanYonetim.Core.Yardimcilar;
using Microsoft.Data.Sqlite;

namespace ApartmanYonetim.Tests;

public class KullaniciTestleri : IDisposable
{
    private readonly TestOrtami _o = new();

    public void Dispose() => _o.Dispose();

    private YoneticiKullanici YoneticiEkle(string ad = "yonetici", string parola = "gizli123")
    {
        var yonetici = new YoneticiKullanici { KullaniciAdi = ad };
        yonetici.ParolaBelirle(parola);
        _o.Kullanicilar.Kaydet(yonetici);
        return yonetici;
    }

    [Fact]
    public void AyniParola_FarkliTuzlaFarkliHashUretir()
    {
        string tuz1 = ParolaYardimcisi.TuzUret(), tuz2 = ParolaYardimcisi.TuzUret();
        string hash = ParolaYardimcisi.Hashle("gizli123", tuz1);

        Assert.NotEqual(hash, ParolaYardimcisi.Hashle("gizli123", tuz2));
        Assert.True(ParolaYardimcisi.Dogrula("gizli123", tuz1, hash));
        Assert.False(ParolaYardimcisi.Dogrula("Gizli123", tuz1, hash));
    }

    [Fact]
    public void Parola_VeritabaninaAcikYazilmaz()
    {
        YoneticiEkle(parola: "gizli123");

        using var baglanti = new SqliteConnection($"Data Source={_o.DosyaYolu};Pooling=False");
        baglanti.Open();
        using SqliteCommand komut = baglanti.CreateCommand();
        komut.CommandText = "SELECT ParolaHash || ParolaTuzu FROM Kullanicilar";
        string kayit = (string)komut.ExecuteScalar()!;

        Assert.DoesNotContain("gizli123", kayit);
        Assert.True(kayit.Length > 40);
    }

    [Fact]
    public void DogruBilgilerle_GirisYapilir()
    {
        YoneticiEkle();
        Kullanici kullanici = _o.Giris.GirisYap(" Yonetici ", "gizli123");
        Assert.IsType<YoneticiKullanici>(kullanici);
    }

    [Theory]
    [InlineData("yonetici", "yanlis1")]
    [InlineData("olmayan", "gizli123")]
    [InlineData("", "")]
    public void HataliBilgilerle_GirisReddedilir(string ad, string parola)
    {
        YoneticiEkle();
        Assert.Throws<GirisIstisnasi>(() => _o.Giris.GirisYap(ad, parola));
    }

    [Fact]
    public void PasifHesap_GirisYapamaz()
    {
        YoneticiEkle("birinci");
        YoneticiKullanici ikinci = YoneticiEkle("ikinci");
        ikinci.Aktif = false;
        _o.Kullanicilar.Kaydet(ikinci);

        Assert.Throws<GirisIstisnasi>(() => _o.Giris.GirisYap("ikinci", "gizli123"));
    }

    [Fact]
    public void ParolaDegistirme_EskiParolayiIster()
    {
        YoneticiKullanici k = YoneticiEkle();

        Assert.Throws<IsKuraliIstisnasi>(() => _o.Kullanicilar.ParolaDegistir(k.Id, "yanlis", "yeni1234"));
        _o.Kullanicilar.ParolaDegistir(k.Id, "gizli123", "yeni1234");

        Assert.NotNull(_o.Giris.GirisYap("yonetici", "yeni1234"));
        Assert.Throws<GirisIstisnasi>(() => _o.Giris.GirisYap("yonetici", "gizli123"));
    }

    [Fact]
    public void SonYonetici_SilinemezVePasifYapilamaz()
    {
        YoneticiKullanici k = YoneticiEkle();

        Assert.Throws<IsKuraliIstisnasi>(() => _o.Kullanicilar.Sil(k.Id, oturumdakiKullaniciId: 999));
        k.Aktif = false;
        Assert.Throws<IsKuraliIstisnasi>(() => _o.Kullanicilar.Kaydet(k));
    }

    [Fact]
    public void SakinHesabi_SakineBagliOkunur_IkinciHesapAcilamaz()
    {
        Kiraci sakin = _o.SakinEkle<Kiraci>(_o.DaireEkle());
        var hesap = new SakinKullanici { KullaniciAdi = "ali", SakinId = sakin.Id };
        hesap.ParolaBelirle("sakin123");
        _o.Kullanicilar.Kaydet(hesap);

        var okunan = Assert.IsType<SakinKullanici>(_o.Giris.GirisYap("ali", "sakin123"));
        Assert.Equal(sakin.Id, okunan.SakinId);
        Assert.Equal("Ali Deneme", okunan.GorunenAd);

        var ikinci = new SakinKullanici { KullaniciAdi = "ali2", SakinId = sakin.Id };
        ikinci.ParolaBelirle("sakin123");
        Assert.Throws<IsKuraliIstisnasi>(() => _o.Kullanicilar.Kaydet(ikinci));
    }
}
