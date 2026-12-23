using System.Reflection;
using ApartmanYonetim.Core.Arayuzler;
using ApartmanYonetim.Core.Istisnalar;
using ApartmanYonetim.Core.Servisler;
using ApartmanYonetim.Core.Varliklar;
using ApartmanYonetim.Core.Veri;

namespace ApartmanYonetim.Tests;

/// <summary>İnceleme sırasında bulunup düzeltilen hataların yeniden ortaya çıkmasını önleyen testler.</summary>
public class RegresyonTestleri : IDisposable
{
    private static readonly Donem Mart = TestOrtami.Mart;
    private static readonly Donem Nisan = Mart.AyEkle(1);

    private readonly TestOrtami _o = new();

    public void Dispose() => _o.Dispose();

    // --- Parola ---

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void EskiListeNesnesiKaydedilince_YenilenenParolaKorunur(bool sifirlama)
    {
        var yonetici = new YoneticiKullanici { KullaniciAdi = "yonetici" };
        yonetici.ParolaBelirle("eski1234");
        _o.Kullanicilar.Kaydet(yonetici);
        Kullanici listedeki = _o.Kullanicilar.Listele().Single();

        if (sifirlama)
            _o.Kullanicilar.ParolaSifirla(listedeki.Id, "yeni1234");
        else
            _o.Kullanicilar.ParolaDegistir(listedeki.Id, "eski1234", "yeni1234");
        listedeki.KullaniciAdi = "yonetici2";
        _o.Kullanicilar.Kaydet(listedeki);

        Assert.NotNull(_o.Giris.GirisYap("yonetici2", "yeni1234"));
        Assert.Throws<GirisIstisnasi>(() => _o.Giris.GirisYap("yonetici2", "eski1234"));
    }

    // --- Tarih sınırları ---

    [Fact]
    public void GiderTarihi_DonemAraligiDisindaysa_Reddedilir()
    {
        var gider = new Gider();
        var hata = Assert.Throws<DogrulamaIstisnasi>(() => gider.Tarih = new DateTime(1999, 12, 31));
        Assert.Equal("Tarih", hata.AlanAdi);
        Assert.Throws<DogrulamaIstisnasi>(() => gider.Tarih = new DateTime(2101, 1, 1));

        gider.Tarih = new DateTime(2000, 1, 1, 15, 30, 0);
        gider.TutarBelirle(10m);
        _o.Giderler.Kaydet(gider);

        Assert.Equal([new Donem(2000, 1)], _o.Giderler.DonemleriListele());
        Assert.Equal(-10m, _o.Ozet.OzetGetir(DateTime.Today).KasaBakiyesi);
    }

    [Fact]
    public void EskiTarihliTahsilat_ReddedilirVeKayitOlusmaz()
    {
        Daire daire = _o.BorcluDaireHazirla(Mart);
        int id = _o.Aidatlar.DaireninBorclari(daire.Id, DateTime.Today).Single().AidatId;

        Assert.Throws<DogrulamaIstisnasi>(
            () => _o.Tahsilat.TahsilatYap([id], 100m, OdemeYontemi.Nakit, new DateTime(1999, 1, 1)));

        Assert.Empty(_o.OdemeRepo.TumunuGetir());
        Assert.Equal(1000m, _o.AidatRepo.Getir(id)!.KalanAnapara);
        Assert.Equal(0m, _o.Ozet.OzetGetir(DateTime.Today).KasaBakiyesi);
    }

    // --- Tahsilat ---

    [Fact]
    public void BorcIkiKisiyeAitse_VarsayilanSecimYalnizcaEnEskininBorclusunuKapsar()
    {
        Daire daire = _o.DaireEkle();
        _o.SakinEkle<EvSahibi>(daire, "Sahip");
        Kiraci kiraci = _o.SakinEkle<Kiraci>(daire, "Kiraci");
        _o.Aidatlar.TopluTahakkuk(Mart);
        _o.Aidatlar.TopluTahakkuk(Nisan);
        _o.Sakinler.TasindiYap(kiraci.Id, Nisan.SonGun);
        _o.Aidatlar.TopluTahakkuk(Nisan.AyEkle(1)); // Artık ev sahibine yazılır.
        DateTime tarih = new(2025, 3, 10);
        List<BorcSatiri> borclar = _o.Aidatlar.DaireninBorclari(daire.Id, tarih);
        Assert.Equal(2, borclar.Select(b => b.Aidat.SakinId).Distinct().Count());

        // Tümü birden: iş kuralı reddeder.
        Assert.Throws<IsKuraliIstisnasi>(() => _o.Tahsilat.TahsilatYap(
            borclar.Select(b => b.AidatId).ToList(), 3000m, OdemeYontemi.Nakit, tarih));

        // Ekranın varsayılan seçimi (satır sırasından bağımsız): doğrudan tahsil edilebilir.
        List<BorcSatiri> secim = TahsilatServisi.VarsayilanSecim(borclar.AsEnumerable().Reverse().ToList());
        Assert.Equal([Mart, Nisan], secim.Select(b => b.Aidat.Donem).Order());
        Assert.All(secim, b => Assert.Equal(kiraci.Id, b.Aidat.SakinId));
        Odeme odeme = _o.Tahsilat.TahsilatYap(
            secim.Select(b => b.AidatId).ToList(), secim.Sum(b => b.Toplam), OdemeYontemi.Nakit, tarih);
        Assert.Equal(2000m, odeme.Tutar);
    }

    [Fact]
    public void VarsayilanSecim_BorcYoksaBostur_TekBorcluysaTumudur()
    {
        Assert.Empty(TahsilatServisi.VarsayilanSecim([]));
        Daire daire = _o.BorcluDaireHazirla(Mart, Nisan);
        Assert.Equal(2, TahsilatServisi.VarsayilanSecim(_o.Aidatlar.DaireninBorclari(daire.Id, DateTime.Today)).Count);
    }

    [Fact]
    public void AyniBorcIkiKezGonderilirse_BirKezTahsilEdilir()
    {
        _o.BorcluDaireHazirla(Mart);
        int id = _o.AidatRepo.TumunuGetir().Single().Id;
        DateTime tarih = new(2025, 3, 10);

        Assert.Throws<IsKuraliIstisnasi>(() => _o.Tahsilat.TahsilatYap([id, id], 2000m, OdemeYontemi.Nakit, tarih));
        Odeme odeme = _o.Tahsilat.TahsilatYap([id, id], 1000m, OdemeYontemi.Nakit, tarih);

        Assert.Single(odeme.Kalemler);
        Assert.Equal(1000m, _o.AidatRepo.Getir(id)!.OdenenAnapara);
    }

    [Fact]
    public void MakbuzNumarasi_HerYilBirdenBaslar()
    {
        Daire daire = _o.BorcluDaireHazirla(new Donem(2024, 12), new Donem(2025, 1));
        int[] idler = _o.Aidatlar.DaireninBorclari(daire.Id, DateTime.Today).Select(b => b.AidatId).ToArray();
        string Tahsil(int id, DateTime tarih) => _o.Tahsilat.TahsilatYap([id], 100m, OdemeYontemi.Nakit, tarih).MakbuzNo;

        Assert.Equal("2024-00001", Tahsil(idler[0], new DateTime(2024, 12, 30)));
        Assert.Equal("2024-00002", Tahsil(idler[0], new DateTime(2024, 12, 31)));
        Assert.Equal("2025-00001", Tahsil(idler[1], new DateTime(2025, 1, 2)));
        Assert.Equal("2024-00003", Tahsil(idler[0], new DateTime(2024, 12, 31))); // Önceki yılın sırası bozulmaz.
        Assert.Equal("2025-00002", Tahsil(idler[1], new DateTime(2025, 1, 3)));
    }

    // --- Tahakkuk sorumlusu ---

    [Fact]
    public void GecmisAyTahakkuku_OAyOturanKisiyeYazilir()
    {
        Daire daire = _o.DaireEkle();
        EvSahibi sahip = _o.SakinEkle<EvSahibi>(daire, "Sahip");
        Kiraci kiraci = _o.SakinEkle<Kiraci>(daire, "Kiraci");
        _o.Sakinler.TasindiYap(kiraci.Id, Nisan.IlkGun); // Nisan'ın ilk gününde hâlâ oturuyordu.

        _o.Aidatlar.TopluTahakkuk(Mart);
        _o.Aidatlar.TopluTahakkuk(Nisan);
        _o.Aidatlar.TopluTahakkuk(Nisan.AyEkle(1));

        Assert.Equal(kiraci.Id, _o.AidatRepo.DonemeGoreGetir(Mart).Single().SakinId);
        Assert.Equal(kiraci.Id, _o.AidatRepo.DonemeGoreGetir(Nisan).Single().SakinId);
        Assert.Equal(sahip.Id, _o.AidatRepo.DonemeGoreGetir(Nisan.AyEkle(1)).Single().SakinId);
    }

    [Fact]
    public void AyIcindeKiraciDegisirse_BorcSonOturanaYazilir()
    {
        Daire daire = _o.DaireEkle();
        Kiraci KiraciEkle(string ad, int girisGunu, int cikisGunu)
        {
            var kiraci = new Kiraci
            {
                DaireId = daire.Id, Ad = ad, Soyad = "Deneme", Telefon = "05550000000",
                GirisTarihi = new DateTime(2025, 3, girisGunu)
            };
            _o.Sakinler.Kaydet(kiraci);
            _o.Sakinler.TasindiYap(kiraci.Id, new DateTime(2025, 3, cikisGunu));
            return kiraci;
        }
        KiraciEkle("Birinci", 1, 10);
        Kiraci sonOturan = KiraciEkle("Ikinci", 11, 25);
        KiraciEkle("Ucuncu", 5, 9); // Sonradan kaydedilse de daha önce çıkmıştır.

        _o.Aidatlar.TopluTahakkuk(Mart);

        Assert.Equal(sonOturan.Id, Assert.Single(_o.AidatRepo.TumunuGetir()).SakinId);
        // Sonraki ay kimse oturmadığı için borç yazılmaz.
        Assert.Throws<IsKuraliIstisnasi>(() => _o.Aidatlar.TopluTahakkuk(Nisan));
    }

    // --- Sakin ve daire ---

    [Theory]
    [InlineData("0555000", 1)]
    [InlineData("0555 000", 1)]
    [InlineData("05550 0000 00", 1)]
    [InlineData("0555001", 0)]
    public void TelefonAramasi_BosluklariDikkateAlmaz(string aranan, int beklenen)
    {
        _o.SakinEkle<Kiraci>(_o.DaireEkle());
        Assert.Equal(beklenen, _o.Sakinler.Ara(aranan, null, null).Count);
    }

    [Fact]
    public void SakinBaskaDaireyeGecince_IkiDaireninDurumuDaGuncellenir()
    {
        Daire eski = _o.DaireEkle(1), yeni = _o.DaireEkle(2);
        Kiraci sakin = _o.SakinEkle<Kiraci>(eski);

        sakin.DaireId = yeni.Id;
        _o.Sakinler.Kaydet(sakin);

        Assert.Equal(DaireDurumu.Bos, _o.DaireRepo.Getir(eski.Id)!.Durum);
        Assert.Equal(DaireDurumu.Dolu, _o.DaireRepo.Getir(yeni.Id)!.Durum);
    }

    [Fact]
    public void TasindiGeriAlininca_SakinAktifDaireDoluOlur()
    {
        Daire daire = _o.DaireEkle();
        Kiraci sakin = _o.SakinEkle<Kiraci>(daire);
        Assert.Throws<IsKuraliIstisnasi>(() => _o.Sakinler.TasindiGeriAl(sakin.Id)); // Henüz taşınmadı.
        _o.Sakinler.TasindiYap(sakin.Id, DateTime.Today);

        _o.Sakinler.TasindiGeriAl(sakin.Id);

        Assert.True(_o.SakinRepo.Getir(sakin.Id)!.Aktif);
        Assert.Equal(DaireDurumu.Dolu, _o.DaireRepo.Getir(daire.Id)!.Durum);
    }

    [Fact]
    public void DaireyeYeniKiraciYerlestiyse_TasindiGeriAlinamaz()
    {
        Daire daire = _o.DaireEkle();
        Kiraci eski = _o.SakinEkle<Kiraci>(daire, "Eski");
        _o.Sakinler.TasindiYap(eski.Id, DateTime.Today);
        _o.SakinEkle<Kiraci>(daire, "Yeni");

        Assert.Throws<IsKuraliIstisnasi>(() => _o.Sakinler.TasindiGeriAl(eski.Id));
        Assert.False(_o.SakinRepo.Getir(eski.Id)!.Aktif);
    }

    [Fact]
    public void DaireDurumu_TadilatVeDolulukKurali()
    {
        var daire = new Daire();
        daire.TadilatBelirle(true);
        daire.DoluluguGuncelle([]);
        Assert.Equal(DaireDurumu.Tadilatta, daire.Durum); // Boş dairenin tadilat bilgisi korunur.

        daire.DoluluguGuncelle([new Kiraci()]);
        Assert.Equal(DaireDurumu.Dolu, daire.Durum);
        Assert.Throws<IsKuraliIstisnasi>(() => daire.TadilatBelirle(true));

        daire.DoluluguGuncelle([]);
        Assert.Equal(DaireDurumu.Bos, daire.Durum);
    }

    // --- Rapor, ayar ve tasarım ---

    [Fact]
    public void BorcluListesi_GecmisTarihIcinHazirlanmaz()
    {
        Assert.Throws<IsKuraliIstisnasi>(() => _o.Raporlar.BorcluListesiOlustur(DateTime.Today.AddDays(-1)));
        Assert.NotNull(_o.Raporlar.BorcluListesiOlustur(DateTime.Today.AddDays(30)));
    }

    [Fact]
    public void AyarKaydedilince_DinleyenlereHaberVerilir()
    {
        string? gorulenAd = null;
        _o.Aidatlar.AyarlarDegisti += (_, _) => gorulenAd = _o.Aidatlar.AyarGetir().ApartmanAdi;

        _o.Aidatlar.AyarKaydet(new ApartmanAyari { ApartmanAdi = "Yeni Ad" });

        Assert.Equal("Yeni Ad", gorulenAd);
    }

    [Fact]
    public void Kullanicilar_RoleOzelYetkileriniKendiBelirler()
    {
        Kullanici yonetici = new YoneticiKullanici();
        Kullanici sakin = new SakinKullanici { SakinId = 7 };

        Assert.True(yonetici.DuyuruYonetebilir && yonetici.TalepYanitlayabilir);
        Assert.Null(yonetici.BagliSakinId);
        Assert.False(sakin.DuyuruYonetebilir || sakin.TalepYanitlayabilir);
        Assert.Equal(7, sakin.BagliSakinId);
    }

    [Fact]
    public void MakbuzRepository_GuncellemeVeSilmeSunmaz()
    {
        Assert.False(typeof(IRepository<Odeme>).IsAssignableFrom(typeof(OdemeRepository)));
        Assert.True(typeof(IEklemeliRepository<Odeme>).IsAssignableFrom(typeof(IOdemeRepository)));

        IEnumerable<MethodInfo> metotlar = typeof(IOdemeRepository).GetInterfaces().Append(typeof(IOdemeRepository))
            .Append(typeof(OdemeRepository)).SelectMany(t => t.GetMethods());
        Assert.DoesNotContain(metotlar, m => m.Name is "Guncelle" or "Sil");
    }
}
