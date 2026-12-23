using ApartmanYonetim.Core.Istisnalar;
using ApartmanYonetim.Core.Servisler;
using ApartmanYonetim.Core.Varliklar;

namespace ApartmanYonetim.Tests;

public class TahakkukVeTahsilatTestleri : IDisposable
{
    private static readonly Donem Mart = TestOrtami.Mart;
    private static readonly Donem Nisan = Mart.AyEkle(1);

    private readonly TestOrtami _o = new();

    public void Dispose() => _o.Dispose();

    [Fact]
    public void AyniAy_IkiKezTahakkukEttirilemez()
    {
        _o.BorcluDaireHazirla(Mart);

        Assert.Throws<IsKuraliIstisnasi>(() => _o.Aidatlar.TopluTahakkuk(Mart));
        Assert.Single(_o.AidatRepo.DonemeGoreGetir(Mart));
    }

    [Fact]
    public void SonradanDolanDaire_YalnizcaEksikBorcuAlir()
    {
        _o.BorcluDaireHazirla(Mart);
        _o.SakinEkle<Kiraci>(_o.DaireEkle(2));

        TahakkukSonucu sonuc = _o.Aidatlar.TopluTahakkuk(Mart);

        Assert.Equal(1, sonuc.Eklenen);
        Assert.Equal(1, sonuc.Atlanan);
        Assert.Equal(2, _o.AidatRepo.DonemeGoreGetir(Mart).Count);
    }

    [Fact]
    public void AyniDonemIkinciKayit_VeritabanindaDaEngellenir()
    {
        _o.BorcluDaireHazirla(Mart);
        Aidat mevcut = _o.AidatRepo.TumunuGetir().Single();
        var kopya = new Aidat(mevcut.DaireId, mevcut.SakinId, Mart, 1000m, mevcut.SonOdemeTarihi);

        Assert.Throws<IsKuraliIstisnasi>(() => _o.AidatRepo.Ekle(kopya));
    }

    [Fact]
    public void BosDaire_Atlanir_KiraciVarsaBorcKiraciyaYazilir()
    {
        Daire daire = _o.DaireEkle(1);
        _o.DaireEkle(2); // boş
        _o.SakinEkle<EvSahibi>(daire, "Sahip");
        Kiraci kiraci = _o.SakinEkle<Kiraci>(daire, "Kiraci");

        _o.Aidatlar.TopluTahakkuk(Mart);

        Aidat aidat = Assert.Single(_o.AidatRepo.TumunuGetir());
        Assert.Equal(kiraci.Id, aidat.SakinId);
    }

    [Fact]
    public void UzakGelecek_TahakkukEttirilemez()
    {
        _o.BorcluDaireHazirla();
        Assert.Throws<IsKuraliIstisnasi>(
            () => _o.Aidatlar.TopluTahakkuk(Donem.TarihtenOlustur(DateTime.Today).AyEkle(2)));
    }

    [Fact]
    public void Odeme_EnEskiBorctanBaslayarakDagitilir()
    {
        Daire daire = _o.BorcluDaireHazirla(Mart, Nisan);
        DateTime tarih = new(2025, 3, 10); // Gecikme yok.
        int[] idler = _o.Aidatlar.DaireninBorclari(daire.Id, tarih).Select(b => b.AidatId).Reverse().ToArray();

        Odeme odeme = _o.Tahsilat.TahsilatYap(idler, 1400m, OdemeYontemi.Havale, tarih, "Deneme");

        Assert.Equal(1400m, odeme.Tutar);
        Assert.Equal([1000m, 400m], odeme.Kalemler.Select(k => k.AnaparaPayi));
        BorcSatiri kalan = Assert.Single(_o.Aidatlar.DaireninBorclari(daire.Id, tarih));
        Assert.Equal(Nisan, kalan.Aidat.Donem);
        Assert.Equal(600m, kalan.Toplam);
    }

    [Fact]
    public void GecikmeliOdeme_GecikmePayiMakbuzaYazilir()
    {
        Daire daire = _o.BorcluDaireHazirla(Mart);
        DateTime tarih = new(2025, 3, 25);
        BorcSatiri borc = _o.Aidatlar.DaireninBorclari(daire.Id, tarih).Single();
        Assert.Equal(1010m, borc.Toplam);

        Odeme odeme = _o.Tahsilat.TahsilatYap([borc.AidatId], borc.Toplam, OdemeYontemi.Nakit, tarih);

        Assert.Equal(10m, odeme.Kalemler.Single().GecikmePayi);
        Assert.Empty(_o.Aidatlar.DaireninBorclari(daire.Id, DateTime.Today));
    }

    [Fact]
    public void BorctanFazlaOdeme_ReddedilirVeKayitOlusmaz()
    {
        Daire daire = _o.BorcluDaireHazirla(Mart);
        int id = _o.Aidatlar.DaireninBorclari(daire.Id, DateTime.Today).Single().AidatId;

        Assert.Throws<IsKuraliIstisnasi>(
            () => _o.Tahsilat.TahsilatYap([id], 1000.01m, OdemeYontemi.Nakit, new DateTime(2025, 3, 10)));
        Assert.Empty(_o.OdemeRepo.TumunuGetir());
        Assert.Equal(1000m, _o.AidatRepo.Getir(id)!.KalanAnapara);
    }

    [Fact]
    public void MakbuzNumarasi_YilIcindeArtar()
    {
        Daire daire = _o.BorcluDaireHazirla(Mart);
        int id = _o.Aidatlar.DaireninBorclari(daire.Id, DateTime.Today).Single().AidatId;
        DateTime tarih = new(2025, 3, 10);

        Assert.Equal("2025-00001", _o.Tahsilat.TahsilatYap([id], 100m, OdemeYontemi.Nakit, tarih).MakbuzNo);
        Assert.Equal("2025-00002", _o.Tahsilat.TahsilatYap([id], 100m, OdemeYontemi.Nakit, tarih).MakbuzNo);
    }

    [Fact]
    public void OdemeAlinmisAidat_Silinemez()
    {
        Daire daire = _o.BorcluDaireHazirla(Mart, Nisan);
        List<BorcSatiri> borclar = _o.Aidatlar.DaireninBorclari(daire.Id, DateTime.Today);
        _o.Tahsilat.TahsilatYap([borclar[0].AidatId], 100m, OdemeYontemi.Nakit, new DateTime(2025, 3, 10));

        Assert.Throws<IsKuraliIstisnasi>(() => _o.Aidatlar.Sil(borclar[0].AidatId));
        _o.Aidatlar.Sil(borclar[1].AidatId);
        Assert.Single(_o.AidatRepo.TumunuGetir());
    }

    [Fact]
    public void KasaBakiyesi_TahsilatEksiGider()
    {
        Daire daire = _o.BorcluDaireHazirla(Mart);
        int id = _o.Aidatlar.DaireninBorclari(daire.Id, DateTime.Today).Single().AidatId;
        DateTime tarih = new(2025, 3, 10);
        _o.Tahsilat.TahsilatYap([id], 800m, OdemeYontemi.Nakit, tarih);
        var gider = new Gider { Kategori = GiderKategorisi.Su, Tarih = tarih };
        gider.TutarBelirle(250.75m);
        _o.Giderler.Kaydet(gider);

        GostergeOzeti ozet = _o.Ozet.OzetGetir(tarih);

        Assert.Equal(549.25m, ozet.KasaBakiyesi);
        Assert.Equal(1000m, ozet.AyTahakkuk);
        Assert.Equal(800m, ozet.AyTahsilat);
        Assert.Equal(200m, ozet.ToplamBorc);
        Assert.Equal(250.75m, ozet.AyGider);
    }
}
