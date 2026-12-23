using ApartmanYonetim.Core.Istisnalar;
using ApartmanYonetim.Core.Varliklar;

namespace ApartmanYonetim.Tests;

/// <summary>Kapsülleme, doğrulama ve çok biçimlilik testleri (veritabanı kullanmaz).</summary>
public class VarlikTestleri
{
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void BosAd_HataVerir(string? ad)
    {
        var hata = Assert.Throws<DogrulamaIstisnasi>(() => new EvSahibi { Ad = ad! });
        Assert.Equal("Ad", hata.AlanAdi);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-50)]
    public void SifirVeyaNegatifGider_HataVerir(int tutar)
        => Assert.Throws<DogrulamaIstisnasi>(() => new Gider().TutarBelirle(tutar));

    [Fact]
    public void GecersizDeger_EskiDegeriBozmaz()
    {
        var daire = new Daire { Metrekare = 95 };
        Assert.Throws<DogrulamaIstisnasi>(() => daire.Metrekare = -1);
        Assert.Equal(95, daire.Metrekare);
    }

    [Fact]
    public void Telefon_OrtakBicimeCevrilir()
        => Assert.Equal("0555 123 45 67", new Kiraci { Telefon = "555-123 4567" }.Telefon);

    [Theory]
    [InlineData("12345")]
    [InlineData("15551234567")]
    public void GecersizTelefon_HataVerir(string telefon)
        => Assert.Throws<DogrulamaIstisnasi>(() => new Kiraci { Telefon = telefon });

    [Fact]
    public void GecersizEposta_HataVerir()
        => Assert.Throws<DogrulamaIstisnasi>(() => new Kiraci { Eposta = "adres-degil" });

    [Fact]
    public void SakinAltSiniflari_FarkliDavranir()
    {
        Sakin evSahibi = new EvSahibi { TapuNo = "123" };
        Sakin kiraci = new Kiraci { SozlesmeBitisTarihi = new DateTime(2027, 1, 31) };

        Assert.Equal("Ev Sahibi", evSahibi.Unvan);
        Assert.Equal("Kiracı", kiraci.Unvan);
        Assert.Equal("Tapu: 123", evSahibi.EkBilgi);
        Assert.Equal("Sözleşme: 31.01.2027", kiraci.EkBilgi);
        Assert.True(kiraci.AidatSorumlulukSirasi < evSahibi.AidatSorumlulukSirasi);
    }

    [Fact]
    public void HesapKalemleri_BakiyeyiKendiYonundeEtkiler()
    {
        var odeme = new Odeme(1, 1, DateTime.Today, OdemeYontemi.Nakit);
        odeme.KalemEkle(new OdemeKalemi(1, new Donem(2025, 1), 900m, 100m));
        var gider = new Gider();
        gider.TutarBelirle(400m);

        List<HesapKalemi> kasa = [odeme, gider];

        Assert.Equal(600m, kasa.Sum(k => k.BakiyeEtkisi));
    }

    [Fact]
    public void Kullanicilar_YetkileriniKendiBelirler()
    {
        Kullanici yonetici = new YoneticiKullanici();
        Kullanici sakin = new SakinKullanici();

        Assert.True(yonetici.YetkisiVarMi(Modul.Giderler));
        Assert.False(yonetici.YetkisiVarMi(Modul.Borclarim));
        Assert.False(sakin.YetkisiVarMi(Modul.Giderler));
        Assert.True(sakin.YetkisiVarMi(Modul.Borclarim));
    }

    [Fact]
    public void Donem_OperatorleriVeYilGecisi()
    {
        var aralik = new Donem(2025, 12);

        Assert.Equal(new Donem(2026, 1), aralik.AyEkle(1));
        Assert.True(aralik < new Donem(2026, 1));
        Assert.Equal("Aralık 2025", aralik.ToString());
        Assert.Equal(aralik, Donem.KoddanOlustur(aralik.Kod));
        Assert.Throws<DogrulamaIstisnasi>(() => new Donem(2025, 13));
    }

    [Fact]
    public void TalepCozuldu_YanitIster()
    {
        var talep = new Talep();
        Assert.Throws<DogrulamaIstisnasi>(() => talep.Yanitla(TalepDurumu.Cozuldu, " ", DateTime.Now));

        talep.Yanitla(TalepDurumu.Cozuldu, "Onarıldı", DateTime.Now);
        Assert.Equal(TalepDurumu.Cozuldu, talep.Durum);
    }
}
