using ApartmanYonetim.Core.Varliklar;

namespace ApartmanYonetim.Core.Servisler;

/// <summary>
/// İlk çalıştırmada programı deneyebilmek için kurgusal örnek veri oluşturur.
/// Kayıtlar normal servisler üzerinden eklendiği için tüm iş kurallarından geçer.
/// </summary>
public class OrnekVeriYukleyici
{
    private const int AySayisi = 6;

    private readonly DaireServisi _daireler;
    private readonly SakinServisi _sakinler;
    private readonly AidatServisi _aidatlar;
    private readonly TahsilatServisi _tahsilat;
    private readonly GiderServisi _giderler;
    private readonly DuyuruServisi _duyurular;
    private readonly TalepServisi _talepler;
    private readonly KullaniciServisi _kullanicilar;

    public OrnekVeriYukleyici(DaireServisi daireler, SakinServisi sakinler, AidatServisi aidatlar,
        TahsilatServisi tahsilat, GiderServisi giderler, DuyuruServisi duyurular,
        TalepServisi talepler, KullaniciServisi kullanicilar)
    {
        _daireler = daireler;
        _sakinler = sakinler;
        _aidatlar = aidatlar;
        _tahsilat = tahsilat;
        _giderler = giderler;
        _duyurular = duyurular;
        _talepler = talepler;
        _kullanicilar = kullanicilar;
    }

    /// <summary>Hiç hesap yoksa veritabanı yeni demektir.</summary>
    public bool GerekliMi => _kullanicilar.Listele().Count == 0;

    public void Yukle(DateTime bugun)
    {
        bugun = bugun.Date;
        Donem buAy = Donem.TarihtenOlustur(bugun);
        Donem ilkAy = buAy.AyEkle(-(AySayisi - 1));

        _aidatlar.AyarKaydet(new ApartmanAyari
        {
            ApartmanAdi = "Çınar Apartmanı",
            Adres = "Örnek Mahallesi, Ihlamur Sokak No: 12, Elazığ",
            AylikAidat = 1250m,
            SonOdemeGunu = 15,
            AylikGecikmeOrani = 5m
        });

        List<Daire> daireler = DaireleriEkle();
        SakinleriEkle(daireler, ilkAy.IlkGun);
        AidatlariEkle(daireler, ilkAy, bugun);
        GiderleriEkle(ilkAy, bugun);
        DuyurulariEkle(bugun);

        Sakin ornekSakin = _sakinler.AktifleriListele().Single(s => s.AdSoyad == "Elif Yıldırım");
        TalepleriEkle(ornekSakin, bugun);
        KullanicilariEkle(ornekSakin);
    }

    private List<Daire> DaireleriEkle()
    {
        string[] tipler = ["2+1", "3+1", "2+1", "3+1", "2+1", "3+1", "1+1", "4+1"];
        int[] metrekareler = [95, 130, 95, 130, 95, 130, 65, 170];

        foreach (string ad in new[] { "A Blok", "B Blok" })
        {
            var blok = new Blok { Ad = ad, KatSayisi = 4 };
            _daireler.BlokKaydet(blok);
            for (int i = 0; i < 8; i++)
            {
                _daireler.DaireKaydet(new Daire
                {
                    BlokId = blok.Id,
                    No = i + 1,
                    Kat = i / 2 + 1,
                    Tip = tipler[i],
                    Metrekare = metrekareler[i]
                });
            }
        }

        // B Blok 8 numaralı daire tadilatta, B Blok 5 ise boş kalır.
        List<Daire> daireler = _daireler.DaireleriListele();
        daireler[15].Durum = DaireDurumu.Tadilatta;
        _daireler.DaireKaydet(daireler[15]);
        return daireler;
    }

    private void SakinleriEkle(List<Daire> daireler, DateTime ilkGun)
    {
        // Daire sırası (0-7: A Blok, 8-15: B Blok), ad, soyad, kiracı mı
        (int Daire, string Ad, string Soyad, bool Kiraci)[] kisiler =
        [
            (0, "Hasan", "Karaca", false), (1, "Zeynep", "Aksoylu", false),
            (2, "Nurten", "Yalçıner", false), (2, "Elif", "Yıldırım", true),
            (3, "Murat", "Özçelik", false), (4, "Ayşegül", "Şentepe", true),
            (5, "İbrahim", "Günaydın", false), (6, "Selin", "Uğurluer", true),
            (7, "Orhan", "Çamlıbel", false), (8, "Fatma", "Işıkhan", false),
            (9, "Kerem", "Doğrusöz", true), (10, "Gülşen", "Taşkıran", false),
            (11, "Burak", "Ergüney", false), (11, "Derya", "Koçoğlu", true),
            (13, "Halil", "Bozdağlı", false), (14, "Pınar", "Söğütlü", true)
        ];

        for (int i = 0; i < kisiler.Length; i++)
        {
            var (daire, ad, soyad, kiraciMi) = kisiler[i];
            DateTime giris = ilkGun.AddMonths(-(3 + i * 2)).AddDays(i);
            Sakin sakin = kiraciMi
                ? new Kiraci { SozlesmeBitisTarihi = ilkGun.AddMonths(8 + i % 6) }
                : new EvSahibi { TapuNo = $"2300-{100 + i * 7}" };
            sakin.DaireId = daireler[daire].Id;
            sakin.Ad = ad;
            sakin.Soyad = soyad;
            sakin.Telefon = $"0555 000 00 {i + 1:00}";
            sakin.Eposta = $"sakin{i + 1:00}@example.com";
            sakin.GirisTarihi = giris;
            _sakinler.Kaydet(sakin);
        }
    }

    private void AidatlariEkle(List<Daire> daireler, Donem ilkAy, DateTime bugun)
    {
        // Her daire için 6 ayın ödeme durumu: Z = zamanında, G = gecikmeli, K = kısmi, - = ödenmedi
        string[] odemeDuzeni =
        [
            "ZZZZZZ", "ZZGZZZ", "ZZZGK-", "ZZZZZ-", "ZGZZZZ", "ZZZZZZ", "GZZ---", "ZZZZZZ",
            "ZZZZZK", "ZZZZ--", "ZZZZZZ", "ZGZZZ-", "", "ZZZZZZ", "ZZZGZ-", ""
        ];
        OdemeYontemi[] yontemler = [OdemeYontemi.Havale, OdemeYontemi.Nakit, OdemeYontemi.KrediKarti];

        for (int ay = 0; ay < AySayisi; ay++)
            _aidatlar.TopluTahakkuk(ilkAy.AyEkle(ay));

        // Makbuz numaraları tarih sırasına uysun diye ödemeler önce listelenir, sonra sırayla kaydedilir.
        var odemeler = new List<(DateTime Tarih, int AidatId, decimal Tutar, OdemeYontemi Yontem)>();
        for (int d = 0; d < daireler.Count; d++)
        {
            List<BorcSatiri> borclar = _aidatlar.DaireninBorclari(daireler[d].Id, bugun);
            for (int ay = 0; ay < borclar.Count; ay++)
            {
                Aidat aidat = borclar[ay].Aidat;
                char durum = odemeDuzeni[d][ay];
                if (durum == '-')
                    continue;

                DateTime tarih = durum == 'G'
                    ? aidat.SonOdemeTarihi.AddDays(9 + d % 5)
                    : aidat.Donem.IlkGun.AddDays((d * 5 + ay * 3) % 14);
                if (tarih > bugun)
                    continue;

                decimal tutar = durum == 'K'
                    ? 600m
                    : aidat.ToplamBorc(tarih, _aidatlar.AyarGetir().AylikGecikmeOrani);
                odemeler.Add((tarih, aidat.Id, tutar, yontemler[(d + ay) % yontemler.Length]));
            }
        }
        foreach (var odeme in odemeler.OrderBy(o => o.Tarih))
            _tahsilat.TahsilatYap([odeme.AidatId], odeme.Tutar, odeme.Yontem, odeme.Tarih);
    }

    private void GiderleriEkle(Donem ilkAy, DateTime bugun)
    {
        for (int ay = 0; ay < AySayisi; ay++)
        {
            DateTime ilkGun = ilkAy.AyEkle(ay).IlkGun;
            GiderEkle(GiderKategorisi.Personel, ilkGun, 4500m, "Kapıcı ücreti");
            GiderEkle(GiderKategorisi.Temizlik, ilkGun.AddDays(4), 2800m, "Merdiven ve ortak alan temizliği");
            GiderEkle(GiderKategorisi.AsansorBakim, ilkGun.AddDays(7), 1500m, "Aylık periyodik asansör bakımı");
            GiderEkle(GiderKategorisi.Elektrik, ilkGun.AddDays(11), 2140.50m + ay * 63.25m, "Ortak alan elektrik faturası");
            GiderEkle(GiderKategorisi.Su, ilkGun.AddDays(13), 980.75m + ay % 3 * 41.40m, "Ortak alan su faturası");
        }
        GiderEkle(GiderKategorisi.Onarim, ilkAy.AyEkle(1).IlkGun.AddDays(17), 1850m, "Giriş kapısı otomatiği değişimi");
        GiderEkle(GiderKategorisi.Onarim, ilkAy.AyEkle(4).IlkGun.AddDays(20), 2400m, "Çatı oluğu onarımı");
        GiderEkle(GiderKategorisi.Diger, ilkAy.AyEkle(5).IlkGun.AddDays(1), 450m, "Kırtasiye ve ilan panosu");

        void GiderEkle(GiderKategorisi kategori, DateTime tarih, decimal tutar, string aciklama)
        {
            if (tarih > bugun)
                return;
            var gider = new Gider { Kategori = kategori, Tarih = tarih, Aciklama = aciklama };
            gider.TutarBelirle(tutar);
            _giderler.Kaydet(gider);
        }
    }

    private void DuyurulariEkle(DateTime bugun)
    {
        DuyuruEkle(48, false, "Çatı oluğu onarımı tamamlandı",
            "Çatı oluklarındaki onarım tamamlanmıştır. Üst katlarda su sızıntısı fark eden sakinlerimizin yönetime bilgi vermesini rica ederiz.");
        DuyuruEkle(20, false, "Otopark düzeni hakkında",
            "Her daire yalnızca kendisine ayrılan park yerini kullanmalıdır. Misafir araçları için arka bahçedeki alan kullanılabilir.");
        DuyuruEkle(9, true, "Asansör bakımı nedeniyle kısa süreli kesinti",
            "Perşembe günü 10.00 - 12.00 saatleri arasında A Blok asansörü bakım nedeniyle kullanılamayacaktır.\r\n\r\nAnlayışınız için teşekkür ederiz.");
        DuyuruEkle(3, true, "Yıllık genel kurul toplantısı",
            "Yıllık olağan genel kurul toplantısı ayın son cumartesi günü saat 14.00'te giriş kattaki toplantı odasında yapılacaktır.\r\n\r\nGündem:\r\n1. Geçen dönemin gelir ve giderleri\r\n2. Yeni dönem işletme projesi\r\n3. Yönetici seçimi\r\n4. Dilek ve öneriler");

        void DuyuruEkle(int gunOnce, bool onemli, string baslik, string icerik) => _duyurular.Kaydet(new Duyuru
        {
            Tarih = bugun.AddDays(-gunOnce).AddHours(10),
            Onemli = onemli,
            Baslik = baslik,
            Icerik = icerik
        });
    }

    private void TalepleriEkle(Sakin ornekSakin, DateTime bugun)
    {
        List<Sakin> sakinler = _sakinler.AktifleriListele();

        TalepEkle(sakinler[0], 34, TalepTuru.Ariza, "Bodrum kat aydınlatması yanmıyor",
            "Depoların bulunduğu koridordaki iki lamba bir haftadır yanmıyor.",
            TalepDurumu.Cozuldu, "Lambalar değiştirildi, sensör ayarı yenilendi.");
        TalepEkle(ornekSakin, 26, TalepTuru.Ariza, "Diyafon çalışmıyor",
            "Dairedeki diyafondan ses gelmiyor, kapı da açılmıyor.",
            TalepDurumu.Cozuldu, "Teknik servis hattı onardı. Sorun devam ederse lütfen bildiriniz.");
        TalepEkle(sakinler[5], 12, TalepTuru.Sikayet, "Gece geç saatlerde gürültü",
            "Hafta içi gece yarısından sonra üst kattan yüksek ses geliyor.",
            TalepDurumu.Islemde, "İlgili daire ile görüşülecek.");
        TalepEkle(ornekSakin, 5, TalepTuru.Ariza, "3. kat koridorunda su sızıntısı",
            "Koridor tavanında nem lekesi oluştu, yağmurlu günlerde damlama oluyor.",
            TalepDurumu.Acik, "");
        TalepEkle(sakinler[9], 2, TalepTuru.Oneri, "Bisiklet park alanı",
            "Arka bahçeye küçük bir bisiklet park demiri yapılabilir mi?",
            TalepDurumu.Acik, "");

        void TalepEkle(Sakin sakin, int gunOnce, TalepTuru tur, string baslik, string aciklama,
            TalepDurumu durum, string yanit)
        {
            DateTime tarih = bugun.AddDays(-gunOnce).AddHours(18).AddMinutes(gunOnce);
            var talep = new Talep { SakinId = sakin.Id, Tur = tur, Baslik = baslik, Aciklama = aciklama, Tarih = tarih };
            _talepler.Olustur(talep);
            if (durum != TalepDurumu.Acik)
                _talepler.Yanitla(talep.Id, durum, yanit, tarih.AddDays(1));
        }
    }

    private void KullanicilariEkle(Sakin ornekSakin)
    {
        var yonetici = new YoneticiKullanici { KullaniciAdi = "admin" };
        yonetici.ParolaBelirle("admin123");
        _kullanicilar.Kaydet(yonetici);

        var sakin = new SakinKullanici { KullaniciAdi = "sakin1", SakinId = ornekSakin.Id };
        sakin.ParolaBelirle("sakin123");
        _kullanicilar.Kaydet(sakin);
    }
}
