using System.Globalization;
using System.Resources;
using ApartmanYonetim.Core.Servisler;
using ApartmanYonetim.Core.Varliklar;
using ApartmanYonetim.Core.Veri;
using ApartmanYonetim.Core.Yardimcilar;
using ApartmanYonetim.UI.Formlar;
using ApartmanYonetim.UI.Yardimcilar;
using DevExpress.Utils.Localization;
using DevExpress.XtraEditors;

namespace ApartmanYonetim.UI;

public static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        ArayuzuHazirla();

        // Beklenmeyen bir hata olursa program kapanmaz, kullanıcıya bilgi verilir.
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) => HataGoster(e.Exception);

        try
        {
            using var veritabani = new Veritabani(Veritabani.VarsayilanYol);
            UygulamaServisleri servisler = ServisleriKur(veritabani);
            OturumDongusu(servisler);
        }
        catch (Exception hata)
        {
            HataGoster(hata);
        }
    }

    /// <summary>
    /// Tabloları hazırlar, repository ve servis nesnelerini oluşturup birbirine bağlar.
    /// Bağımlılıkların elle verildiği tek yer burasıdır (constructor injection).
    /// </summary>
    public static UygulamaServisleri ServisleriKur(Veritabani veritabani)
    {
        VeritabaniSemasi.Olustur(veritabani);

        var bloklar = new BlokRepository(veritabani);
        var daireler = new DaireRepository(veritabani);
        var sakinler = new SakinRepository(veritabani);
        var aidatlar = new AidatRepository(veritabani);
        var odemeler = new OdemeRepository(veritabani);
        var giderler = new GiderRepository(veritabani);
        var duyurular = new DuyuruRepository(veritabani);
        var talepler = new TalepRepository(veritabani);
        var kullanicilar = new KullaniciRepository(veritabani);
        var ayarlar = new AyarRepository(veritabani);

        var aidatServisi = new AidatServisi(aidatlar, sakinler, ayarlar, veritabani);
        var ozetServisi = new OzetServisi(daireler, sakinler, odemeler, giderler, talepler, aidatServisi);
        var servisler = new UygulamaServisleri
        {
            Giris = new GirisServisi(kullanicilar),
            Kullanicilar = new KullaniciServisi(kullanicilar),
            Daireler = new DaireServisi(bloklar, daireler, sakinler, aidatlar),
            Sakinler = new SakinServisi(sakinler, daireler, aidatlar, veritabani),
            Aidatlar = aidatServisi,
            Tahsilat = new TahsilatServisi(aidatlar, odemeler, ayarlar, veritabani),
            Giderler = new GiderServisi(giderler),
            Duyurular = new DuyuruServisi(duyurular),
            Talepler = new TalepServisi(talepler),
            Ozet = ozetServisi,
            Raporlar = new RaporServisi(ayarlar, ozetServisi, aidatServisi)
        };

        var ornekVeri = new OrnekVeriYukleyici(servisler.Daireler, servisler.Sakinler, servisler.Aidatlar,
            servisler.Tahsilat, servisler.Giderler, servisler.Duyurular, servisler.Talepler, servisler.Kullanicilar);
        if (ornekVeri.GerekliMi)
            veritabani.IslemYap(() => ornekVeri.Yukle(DateTime.Today));

        return servisler;
    }

    /// <summary>Dil ve tema ayarları; ilk DevExpress kontrolü oluşturulmadan önce çağrılmalıdır.</summary>
    public static void ArayuzuHazirla()
    {
        TurkceKulturAyarla();
        // DevExpress'in kendi metinleri (takvim, arama paneli, Evet / Hayır düğmeleri) projedeki Türkçe kaynaktan okunur.
        XtraLocalizer.UserResourceManager = new ResourceManager("ApartmanYonetim.UI.DevExpress_Localization", typeof(Program).Assembly);
        Tema.Uygula();
    }

    /// <summary>Para ve tarihlerin bilgisayarın dilinden bağımsız olarak Türkçe görünmesini sağlar.</summary>
    public static void TurkceKulturAyarla()
    {
        CultureInfo.CurrentCulture = Bicim.Turkce;
        CultureInfo.CurrentUICulture = Bicim.Turkce;
        CultureInfo.DefaultThreadCurrentCulture = Bicim.Turkce;
        CultureInfo.DefaultThreadCurrentUICulture = Bicim.Turkce;
    }

    /// <summary>Giriş - ana form döngüsü: "Oturumu Kapat" denirse giriş ekranına dönülür.</summary>
    private static void OturumDongusu(UygulamaServisleri servisler)
    {
        bool devam = true;
        while (devam)
        {
            Kullanici? kullanici;
            using (var girisFormu = new FrmGiris(servisler.Giris))
            {
                Application.Run(girisFormu);
                kullanici = girisFormu.GirisYapan;
            }
            if (kullanici is null)
                return;

            using var anaForm = new FrmAna(servisler, kullanici);
            Application.Run(anaForm);
            devam = anaForm.OturumKapatildi;
        }
    }

    private static void HataGoster(Exception hata)
    {
        XtraMessageBox.Show($"Beklenmeyen bir hata oluştu:\n\n{hata.Message}", "Apartman Yönetim Sistemi",
            MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
