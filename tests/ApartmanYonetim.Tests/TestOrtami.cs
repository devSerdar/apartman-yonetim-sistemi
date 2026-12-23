using ApartmanYonetim.Core.Servisler;
using ApartmanYonetim.Core.Varliklar;
using ApartmanYonetim.Core.Veri;

namespace ApartmanYonetim.Tests;

/// <summary>Her test için geçici klasörde ayrı bir SQLite dosyası ve servisleri hazırlar.</summary>
public sealed class TestOrtami : IDisposable
{
    public static readonly Donem Mart = new(2025, 3);

    public string DosyaYolu { get; } = Path.Combine(Path.GetTempPath(), $"apartman-test-{Guid.NewGuid():N}.db");

    public Veritabani Vt { get; }
    public DaireRepository DaireRepo { get; }
    public SakinRepository SakinRepo { get; }
    public AidatRepository AidatRepo { get; }
    public OdemeRepository OdemeRepo { get; }
    public GiderRepository GiderRepo { get; }
    public KullaniciRepository KullaniciRepo { get; }

    public DaireServisi Daireler { get; }
    public SakinServisi Sakinler { get; }
    public AidatServisi Aidatlar { get; }
    public TahsilatServisi Tahsilat { get; }
    public GiderServisi Giderler { get; }
    public DuyuruServisi Duyurular { get; }
    public TalepServisi Talepler { get; }
    public KullaniciServisi Kullanicilar { get; }
    public GirisServisi Giris { get; }
    public OzetServisi Ozet { get; }
    public RaporServisi Raporlar { get; }

    public TestOrtami()
    {
        Vt = new Veritabani(DosyaYolu);
        VeritabaniSemasi.Olustur(Vt);

        DaireRepo = new DaireRepository(Vt);
        SakinRepo = new SakinRepository(Vt);
        AidatRepo = new AidatRepository(Vt);
        OdemeRepo = new OdemeRepository(Vt);
        GiderRepo = new GiderRepository(Vt);
        KullaniciRepo = new KullaniciRepository(Vt);
        var ayarRepo = new AyarRepository(Vt);
        var talepRepo = new TalepRepository(Vt);

        Daireler = new DaireServisi(new BlokRepository(Vt), DaireRepo, SakinRepo, AidatRepo);
        Sakinler = new SakinServisi(SakinRepo, DaireRepo, AidatRepo, Vt);
        Aidatlar = new AidatServisi(AidatRepo, SakinRepo, ayarRepo, Vt);
        Tahsilat = new TahsilatServisi(AidatRepo, OdemeRepo, ayarRepo, Vt);
        Giderler = new GiderServisi(GiderRepo);
        Duyurular = new DuyuruServisi(new DuyuruRepository(Vt));
        Talepler = new TalepServisi(talepRepo);
        Kullanicilar = new KullaniciServisi(KullaniciRepo);
        Giris = new GirisServisi(KullaniciRepo);
        Ozet = new OzetServisi(DaireRepo, SakinRepo, OdemeRepo, GiderRepo, talepRepo, Aidatlar);
        Raporlar = new RaporServisi(ayarRepo, Ozet, Aidatlar);

        Aidatlar.AyarKaydet(new ApartmanAyari
        {
            ApartmanAdi = "Test Apartmanı",
            AylikAidat = 1000m,
            SonOdemeGunu = 15,
            AylikGecikmeOrani = 3m // 1.000 TL için günde 1 TL gecikme: hesapları okumak kolay olsun.
        });
    }

    public Daire DaireEkle(int no = 1)
    {
        Blok? blok = Daireler.BloklariListele().FirstOrDefault();
        if (blok is null)
        {
            blok = new Blok { Ad = "A Blok", KatSayisi = 5 };
            Daireler.BlokKaydet(blok);
        }
        var daire = new Daire { BlokId = blok.Id, No = no, Kat = 1, Tip = "2+1", Metrekare = 90 };
        Daireler.DaireKaydet(daire);
        return daire;
    }

    public T SakinEkle<T>(Daire daire, string ad = "Ali") where T : Sakin, new()
    {
        var sakin = new T
        {
            DaireId = daire.Id,
            Ad = ad,
            Soyad = "Deneme",
            Telefon = "05550000000",
            GirisTarihi = new DateTime(2024, 1, 1)
        };
        Sakinler.Kaydet(sakin);
        return sakin;
    }

    /// <summary>Bir daire ve ev sahibi oluşturup verilen dönemlere aidat yazar.</summary>
    public Daire BorcluDaireHazirla(params Donem[] donemler)
    {
        Daire daire = DaireEkle();
        SakinEkle<EvSahibi>(daire);
        foreach (Donem donem in donemler)
            Aidatlar.TopluTahakkuk(donem);
        return daire;
    }

    public void Dispose()
    {
        Vt.Dispose();
        File.Delete(DosyaYolu);
    }
}
