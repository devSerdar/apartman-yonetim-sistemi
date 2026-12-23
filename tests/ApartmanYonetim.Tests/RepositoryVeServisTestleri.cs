using System.Text;
using ApartmanYonetim.Core.Arayuzler;
using ApartmanYonetim.Core.Istisnalar;
using ApartmanYonetim.Core.Servisler;
using ApartmanYonetim.Core.Varliklar;

namespace ApartmanYonetim.Tests;

public class RepositoryVeServisTestleri : IDisposable
{
    private readonly TestOrtami _o = new();

    public void Dispose() => _o.Dispose();

    [Fact]
    public void Sakinler_KendiAltSinifiylaGeriOkunur()
    {
        Daire daire = _o.DaireEkle();
        _o.Sakinler.Kaydet(new EvSahibi
        {
            DaireId = daire.Id, Ad = "Işıl", Soyad = "Çağrı", Telefon = "05551112233",
            Eposta = "isil@example.com", TapuNo = "T-1", GirisTarihi = new DateTime(2024, 5, 6)
        });
        _o.Sakinler.Kaydet(new Kiraci
        {
            DaireId = daire.Id, Ad = "Ömer", Soyad = "Şen", Telefon = "05551112244",
            SozlesmeBitisTarihi = new DateTime(2027, 2, 3)
        });

        List<Sakin> okunan = _o.SakinRepo.DaireyeGoreGetir(daire.Id);

        var evSahibi = Assert.IsType<EvSahibi>(okunan[0]);
        Assert.Equal(("Işıl Çağrı", "T-1", new DateTime(2024, 5, 6)), (evSahibi.AdSoyad, evSahibi.TapuNo, evSahibi.GirisTarihi));
        Assert.Equal("A Blok - 1", evSahibi.DaireEtiketi);
        Assert.Equal(new DateTime(2027, 2, 3), Assert.IsType<Kiraci>(okunan[1]).SozlesmeBitisTarihi);
    }

    [Fact]
    public void Gider_EkleGuncelleSil()
    {
        IRepository<Gider> repo = _o.GiderRepo;
        var gider = new Gider { Kategori = GiderKategorisi.AsansorBakim, Tarih = new DateTime(2025, 1, 2), Aciklama = "Bakım" };
        gider.TutarBelirle(1234.56m);

        repo.Ekle(gider);
        Assert.False(gider.YeniMi);
        Assert.Equal(1234.56m, repo.Getir(gider.Id)!.Tutar);

        gider.TutarBelirle(99.90m);
        repo.Guncelle(gider);
        Assert.Equal(99.90m, repo.Getir(gider.Id)!.Tutar);

        repo.Sil(gider.Id);
        Assert.Null(repo.Getir(gider.Id));
    }

    [Fact]
    public void Talep_YanitlaBirlikteGeriOkunur()
    {
        Kiraci sakin = _o.SakinEkle<Kiraci>(_o.DaireEkle());
        var talep = new Talep { SakinId = sakin.Id, Tur = TalepTuru.Ariza, Baslik = "Lamba", Aciklama = "Yanmıyor" };
        _o.Talepler.Olustur(talep);
        _o.Talepler.Yanitla(talep.Id, TalepDurumu.Islemde, "Bakılıyor", new DateTime(2025, 1, 1, 9, 30, 0));

        Talep okunan = Assert.Single(_o.Talepler.Listele(sakin.Id));
        Assert.Equal(TalepDurumu.Islemde, okunan.Durum);
        Assert.Equal("Bakılıyor", okunan.Yanit);
        Assert.Equal(new DateTime(2025, 1, 1, 9, 30, 0), okunan.YanitTarihi);
        Assert.Empty(_o.Talepler.Listele(sakin.Id, TalepDurumu.Acik));
    }

    [Fact]
    public void DaireDurumu_SakinGirisCikisiylaDegisir()
    {
        Daire daire = _o.DaireEkle();
        Assert.Equal(DaireDurumu.Bos, _o.DaireRepo.Getir(daire.Id)!.Durum);

        Kiraci sakin = _o.SakinEkle<Kiraci>(daire);
        Assert.Equal(DaireDurumu.Dolu, _o.DaireRepo.Getir(daire.Id)!.Durum);

        _o.Sakinler.TasindiYap(sakin.Id, DateTime.Today);
        Assert.Equal(DaireDurumu.Bos, _o.DaireRepo.Getir(daire.Id)!.Durum);
        Assert.False(_o.SakinRepo.Getir(sakin.Id)!.Aktif);
    }

    [Fact]
    public void AyniDaireyeIkinciKiraci_Eklenemez()
    {
        Daire daire = _o.DaireEkle();
        _o.SakinEkle<Kiraci>(daire);
        Assert.Throws<IsKuraliIstisnasi>(() => _o.SakinEkle<Kiraci>(daire, "Veli"));
    }

    [Fact]
    public void BagliKayitlar_SilmeyiEngeller()
    {
        Daire daire = _o.BorcluDaireHazirla(TestOrtami.Mart);
        Sakin sakin = _o.SakinRepo.DaireyeGoreGetir(daire.Id).Single();

        Assert.Throws<IsKuraliIstisnasi>(() => _o.Sakinler.Sil(sakin.Id));
        Assert.Throws<IsKuraliIstisnasi>(() => _o.Daireler.DaireSil(daire.Id));
        Assert.Throws<IsKuraliIstisnasi>(() => _o.Daireler.BlokSil(daire.BlokId));
        // Servis atlansa bile yabancı anahtar kısıtı korur.
        Assert.Throws<IsKuraliIstisnasi>(() => _o.SakinRepo.Sil(sakin.Id));
    }

    [Fact]
    public void Arama_TurkceBuyukKucukHarfDuyarsizdir()
    {
        _o.SakinEkle<Kiraci>(_o.DaireEkle(), "Işıl");
        Assert.Single(_o.Sakinler.Ara("ışıl", null, null));
        Assert.Single(_o.Sakinler.Ara("a blok", SakinTipi.Kiraci, true));
        Assert.Empty(_o.Sakinler.Ara("ışıl", SakinTipi.EvSahibi, null));
    }

    [Fact]
    public void Islem_HataOlursaGeriAlinir()
    {
        Assert.Throws<InvalidOperationException>(() => _o.Vt.IslemYap(() =>
        {
            _o.DaireEkle();
            throw new InvalidOperationException();
        }));
        Assert.Empty(_o.DaireRepo.TumunuGetir());
        _o.DaireEkle(); // Bağlantı kullanılabilir durumda kalmalı.
        Assert.Single(_o.DaireRepo.TumunuGetir());
    }

    [Theory]
    [InlineData("2026-12-23")]
    [InlineData("2026-03-01")]
    public void OrnekVeri_HerTarihteTutarliYuklenir(string tarihMetni)
    {
        DateTime bugun = DateTime.Parse(tarihMetni);
        var yukleyici = new OrnekVeriYukleyici(_o.Daireler, _o.Sakinler, _o.Aidatlar, _o.Tahsilat,
            _o.Giderler, _o.Duyurular, _o.Talepler, _o.Kullanicilar);
        Assert.True(yukleyici.GerekliMi);

        _o.Vt.IslemYap(() => yukleyici.Yukle(bugun));

        Assert.False(yukleyici.GerekliMi);
        Assert.Equal(16, _o.DaireRepo.TumunuGetir().Count);
        Assert.Equal(14 * 6, _o.AidatRepo.TumunuGetir().Count);
        Assert.All(_o.OdemeRepo.TumunuGetir(), odeme => Assert.True(odeme.Tarih <= bugun));
        Assert.True(_o.Ozet.OzetGetir(bugun).KasaBakiyesi > 0);
        // Makbuzlardaki anapara toplamı, aidatlarda ödenmiş görünen toplamla aynı olmalı.
        Assert.Equal(_o.AidatRepo.TumunuGetir().Sum(a => a.OdenenAnapara),
            _o.OdemeRepo.TumunuGetir().SelectMany(o => o.Kalemler).Sum(k => k.AnaparaPayi));
        Assert.IsType<YoneticiKullanici>(_o.Giris.GirisYap("admin", "admin123"));
        Assert.IsType<SakinKullanici>(_o.Giris.GirisYap("sakin1", "sakin123"));
    }

    [Fact]
    public void Raporlar_GecerliPdfUretir()
    {
        Daire daire = _o.BorcluDaireHazirla(TestOrtami.Mart);
        int id = _o.Aidatlar.DaireninBorclari(daire.Id, DateTime.Today).Single().AidatId;
        Odeme odeme = _o.Tahsilat.TahsilatYap([id], 300m, OdemeYontemi.Nakit, new DateTime(2025, 3, 10));

        IRapor[] raporlar =
        [
            _o.Raporlar.MakbuzOlustur(odeme),
            _o.Raporlar.GelirGiderOlustur(TestOrtami.Mart),
            _o.Raporlar.BorcluListesiOlustur(DateTime.Today)
        ];

        foreach (IRapor rapor in raporlar)
        {
            string yol = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.pdf");
            try
            {
                rapor.PdfKaydet(yol);
                Assert.Equal("%PDF-", Encoding.ASCII.GetString(File.ReadAllBytes(yol), 0, 5));
            }
            finally
            {
                File.Delete(yol);
            }
        }
    }
}
