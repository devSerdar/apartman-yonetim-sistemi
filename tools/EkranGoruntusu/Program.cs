using ApartmanYonetim.Core.Arayuzler;
using ApartmanYonetim.Core.Servisler;
using ApartmanYonetim.Core.Varliklar;
using ApartmanYonetim.Core.Veri;
using ApartmanYonetim.UI;
using ApartmanYonetim.UI.Formlar;

namespace EkranGoruntusu;

/// <summary>
/// Rapor için yardımcı araç: geçici bir örnek veritabanı kurar, tüm formların görüntüsünü
/// docs/ekran-goruntuleri, örnek PDF'leri docs/ornek-pdf klasörüne kaydeder.
/// Görüntü ekrandan değil doğrudan formun kendisinden alındığı için DevExpress'in deneme sürümü
/// penceresi açılsa bile görüntülere girmez; pencere kapatılınca araç devam eder.
/// </summary>
internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        ApartmanYonetim.UI.Program.ArayuzuHazirla();

        string kok = ProjeKokunuBul();
        string resimKlasoru = Path.Combine(kok, "docs", "ekran-goruntuleri");
        string pdfKlasoru = Path.Combine(kok, "docs", "ornek-pdf");
        Directory.CreateDirectory(resimKlasoru);
        Directory.CreateDirectory(pdfKlasoru);

        string dbYolu = Path.Combine(Path.GetTempPath(), $"apartman-ekran-{Guid.NewGuid():N}.db");
        try
        {
            using var veritabani = new Veritabani(dbYolu);
            UygulamaServisleri servisler = ApartmanYonetim.UI.Program.ServisleriKur(veritabani);
            FormlariKaydet(servisler, resimKlasoru);
            PdfleriKaydet(servisler, pdfKlasoru);
        }
        finally
        {
            File.Delete(dbYolu);
        }
    }

    private static void FormlariKaydet(UygulamaServisleri s, string klasor)
    {
        Kullanici yonetici = s.Giris.GirisYap("admin", "admin123");
        Kullanici sakin = s.Giris.GirisYap("sakin1", "sakin123");
        Sakin kiraci = s.Sakinler.AktifleriListele().First(k => k is Kiraci);

        using (var giris = new FrmGiris(s.Giris))
        {
            Goster(giris);
            giris.Controls["txtKullaniciAdi"]!.Text = "admin";
            giris.Controls["txtParola"]!.Text = "admin123";
            Yakala(giris, "01-giris");
        }

        using (var ana = new FrmAna(s, yonetici))
        {
            Goster(ana);
            Yakala(ana, "02-ana-sayfa");
            Sayfa(ana, Modul.Daireler, "03-blok-ve-daireler");
            Sayfa(ana, Modul.Sakinler, "06-sakinler");
            Sayfa(ana, Modul.Aidatlar, "08-aidatlar");
            ana.SayfaAc(Modul.Tahsilat);
            AcikSayfa<FrmTahsilat>(ana).DaireSec(kiraci.DaireId);
            Yakala(ana, "11-tahsilat");
            Sayfa(ana, Modul.Giderler, "12-giderler");
            Sayfa(ana, Modul.Duyurular, "14-duyurular");
            Sayfa(ana, Modul.Talepler, "16-talepler");
            Sayfa(ana, Modul.Raporlar, "18-raporlar");
            Sayfa(ana, Modul.Kullanicilar, "19-kullanicilar");
        }

        Pencere(new FrmBlokDetay(s.Daireler, s.Daireler.BloklariListele()[0]), "04-blok-detay");
        Pencere(new FrmDaireDetay(s.Daireler, s.Daireler.DaireleriListele()[0]), "05-daire-detay");
        Pencere(new FrmSakinDetay(s.Sakinler, s.Daireler, kiraci), "07-sakin-detay");
        Pencere(new FrmTahakkuk(s.Aidatlar), "09-toplu-tahakkuk");
        Pencere(new FrmAyarlar(s.Aidatlar), "10-aidat-ayarlari");
        Pencere(new FrmGiderDetay(s.Giderler, s.Giderler.Listele()[0]), "13-gider-detay");
        Pencere(new FrmDuyuruDetay(s.Duyurular, s.Duyurular.Listele()[0]), "15-duyuru-detay");
        Pencere(new FrmTalepYanit(s.Talepler, s.Talepler.Listele(durum: TalepDurumu.Islemde)[0]), "17-talep-yanit");
        Pencere(new FrmKullaniciDetay(s.Kullanicilar, s.Sakinler, null), "20-kullanici-detay");
        Pencere(new FrmParola(s.Kullanicilar, sakin, eskiParolaIste: false), "21-parola-sifirla");
        Pencere(new FrmParola(s.Kullanicilar, sakin, eskiParolaIste: true), "22-parola-degistir");

        using (var ana = new FrmAna(s, sakin))
        {
            Goster(ana);
            Yakala(ana, "23-sakin-borclarim");
            Sayfa(ana, Modul.Duyurular, "24-sakin-duyurular");
            Sayfa(ana, Modul.Talepler, "25-sakin-talepler");
        }

        using (var talep = new FrmTalepDetay(s.Talepler, kiraci.Id))
        {
            Goster(talep);
            talep.Controls["txtBaslik"]!.Text = "Otopark kapısı geç açılıyor";
            talep.Controls["txtAciklama"]!.Text = "Uzaktan kumandaya bastıktan sonra kapı ancak ikinci denemede açılıyor.";
            Yakala(talep, "26-yeni-talep");
        }

        Donem gecenAy = Donem.TarihtenOlustur(DateTime.Today).AyEkle(-1);
        Pencere(new FrmRaporOnizleme(s.Raporlar.GelirGiderOlustur(gecenAy)), "27-rapor-onizleme");

        void Sayfa(FrmAna ana, Modul modul, string ad)
        {
            ana.SayfaAc(modul);
            Yakala(ana, ad);
        }

        void Pencere(Form form, string ad)
        {
            using (form)
            {
                Goster(form);
                Yakala(form, ad);
            }
        }

        void Yakala(Form form, string ad)
        {
            // Çekim sırasında pencereler simge durumuna küçültülmüş olabilir.
            if (form.WindowState == FormWindowState.Minimized)
                form.WindowState = FormWindowState.Normal;
            OlaylariIsle();
            PencereYakalayici.Kaydet(form, Path.Combine(klasor, ad + ".png"));
            Console.WriteLine($"{ad}.png  {form.Width}x{form.Height}");
        }
    }

    private static void PdfleriKaydet(UygulamaServisleri s, string klasor)
    {
        Donem gecenAy = Donem.TarihtenOlustur(DateTime.Today).AyEkle(-1);
        Odeme makbuz = s.Tahsilat.SonOdemeler(int.MaxValue)
            .First(o => o.Kalemler.Any(k => k.GecikmePayi > 0));

        IRapor[] raporlar =
        [
            s.Raporlar.MakbuzOlustur(makbuz),
            s.Raporlar.GelirGiderOlustur(gecenAy),
            s.Raporlar.BorcluListesiOlustur(DateTime.Today)
        ];
        foreach (IRapor rapor in raporlar)
        {
            rapor.PdfKaydet(Path.Combine(klasor, rapor.OnerilenDosyaAdi));
            Console.WriteLine(rapor.OnerilenDosyaAdi);
        }
    }

    private static T AcikSayfa<T>(FrmAna ana) where T : FrmTaban
        => ana.Controls["pnlIcerik"]!.Controls.OfType<T>().Single();

    /// <summary>Formu, çalışan kişiyi rahatsız etmemesi için ekranın dışında açar.</summary>
    private static void Goster(Form form)
    {
        form.ShowInTaskbar = false;
        form.StartPosition = FormStartPosition.Manual;
        form.Location = new Point(-5000, 100);
        form.Show();
        OlaylariIsle();
    }

    private static void OlaylariIsle()
    {
        for (int i = 0; i < 5; i++)
        {
            Application.DoEvents();
            Thread.Sleep(30);
        }
    }

    private static string ProjeKokunuBul()
    {
        DirectoryInfo? klasor = new(AppContext.BaseDirectory);
        while (klasor is not null && !File.Exists(Path.Combine(klasor.FullName, "ApartmanYonetim.sln")))
            klasor = klasor.Parent;
        return klasor?.FullName ?? throw new DirectoryNotFoundException("ApartmanYonetim.sln bulunamadı.");
    }
}
