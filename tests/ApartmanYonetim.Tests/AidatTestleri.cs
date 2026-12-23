using ApartmanYonetim.Core.Istisnalar;
using ApartmanYonetim.Core.Varliklar;

namespace ApartmanYonetim.Tests;

/// <summary>Gecikme bedeli ve kısmi ödeme hesapları. Aylık %3 oranla 1.000 TL için günlük bedel 1 TL'dir.</summary>
public class AidatTestleri
{
    private const decimal Oran = 3m;
    private static readonly DateTime SonOdeme = new(2025, 3, 15);

    private static Aidat YeniAidat() => new(1, 1, TestOrtami.Mart, 1000m, SonOdeme);

    [Fact]
    public void SonOdemeGunu_GecikmeIslemez()
    {
        Aidat aidat = YeniAidat();
        Assert.Equal(0m, aidat.GecikmeBedeli(SonOdeme, Oran));
        Assert.False(aidat.GeciktiMi(SonOdeme));
    }

    [Theory]
    [InlineData(1, 1)]
    [InlineData(10, 10)]
    [InlineData(60, 60)]
    public void Gecikme_GunSayisiylaOrantilidir(int gun, int beklenen)
    {
        Aidat aidat = YeniAidat();
        Assert.Equal(beklenen, aidat.GecikmeBedeli(SonOdeme.AddDays(gun), Oran));
        Assert.True(aidat.GeciktiMi(SonOdeme.AddDays(gun)));
    }

    [Fact]
    public void KismiOdeme_OnceGecikmeyiSonraAnaparayiKapatir()
    {
        Aidat aidat = YeniAidat();

        OdemeKalemi kalem = aidat.OdemeUygula(410m, SonOdeme.AddDays(10), Oran);

        Assert.Equal(10m, kalem.GecikmePayi);
        Assert.Equal(400m, kalem.AnaparaPayi);
        Assert.Equal(600m, aidat.KalanAnapara);
        Assert.Equal(OdemeDurumu.Kismi, aidat.Durum);
        // Kalan 600 TL'ye 10 gün daha: 6 TL.
        Assert.Equal(6m, aidat.GecikmeBedeli(SonOdeme.AddDays(20), Oran));
    }

    [Fact]
    public void GecikmedenAzOdeme_KalanGecikmeyiDevreder()
    {
        Aidat aidat = YeniAidat();

        aidat.OdemeUygula(4m, SonOdeme.AddDays(10), Oran);

        Assert.Equal(1000m, aidat.KalanAnapara);
        Assert.Equal(6m, aidat.DevredenGecikme);
        Assert.Equal(OdemeDurumu.Kismi, aidat.Durum);
        Assert.Equal(11m, aidat.GecikmeBedeli(SonOdeme.AddDays(15), Oran));
    }

    [Fact]
    public void VadedenOnceKismiOdeme_GecikmeVadedenBaslar()
    {
        Aidat aidat = YeniAidat();

        aidat.OdemeUygula(500m, SonOdeme.AddDays(-10), Oran);

        Assert.Equal(5m, aidat.GecikmeBedeli(SonOdeme.AddDays(10), Oran));
    }

    [Fact]
    public void TamOdeme_BorcuKapatir()
    {
        Aidat aidat = YeniAidat();

        aidat.OdemeUygula(1010m, SonOdeme.AddDays(10), Oran);

        Assert.Equal(OdemeDurumu.Odendi, aidat.Durum);
        Assert.Equal(0m, aidat.ToplamBorc(SonOdeme.AddDays(100), Oran));
        Assert.Throws<IsKuraliIstisnasi>(() => aidat.OdemeUygula(1m, SonOdeme.AddDays(11), Oran));
    }

    [Fact]
    public void BorctanFazlaVeyaGeriyeDonukOdeme_Reddedilir()
    {
        Aidat aidat = YeniAidat();
        Assert.Throws<IsKuraliIstisnasi>(() => aidat.OdemeUygula(1000.01m, SonOdeme, Oran));

        aidat.OdemeUygula(100m, SonOdeme, Oran);
        Assert.Throws<IsKuraliIstisnasi>(() => aidat.OdemeUygula(100m, SonOdeme.AddDays(-1), Oran));
    }
}
