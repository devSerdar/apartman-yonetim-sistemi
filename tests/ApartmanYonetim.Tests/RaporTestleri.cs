using System.Drawing;
using ApartmanYonetim.Core.Arayuzler;
using ApartmanYonetim.Core.Raporlar;
using ApartmanYonetim.Core.Servisler;
using ApartmanYonetim.Core.Varliklar;
using DevExpress.XtraPrinting;
using DevExpress.XtraPrinting.Native;
using DevExpress.XtraReports.UI;

namespace ApartmanYonetim.Tests;

/// <summary>Raporların sayfalarında yazan bilgileri denetler.</summary>
public class RaporTestleri
{
    private static readonly ApartmanAyari Ayar = new() { ApartmanAdi = "Çınar Apartmanı", Adres = "Ihlamur Sokak" };

    [Fact]
    public void Makbuz_KalemleriVeToplamiYazar()
    {
        Odeme odeme = OdemeOlustur("Işıl Öğüt", "Elden alındı", new DateTime(2026, 3, 10),
            new OdemeKalemi(1, new Donem(2026, 2), 1000m, 50m), new OdemeKalemi(2, new Donem(2026, 3), 250.5m, 0m));

        List<string> yazilar = Sayfalar(new MakbuzRaporu(Ayar, odeme)).Single();

        Assert.Contains("Çınar Apartmanı", yazilar);
        Assert.Contains("TAHSİLAT MAKBUZU", yazilar);
        Assert.Contains("Makbuz No: 2026-00001", yazilar);
        Assert.Contains("Işıl Öğüt", yazilar);
        Assert.Contains("10.03.2026", yazilar);
        Assert.Contains("Elden alındı", yazilar);
        ArkaArkaya(yazilar, "Şubat 2026", "1.000,00 ₺", "50,00 ₺", "1.050,00 ₺");
        ArkaArkaya(yazilar, "Mart 2026", "250,50 ₺", "0,00 ₺", "250,50 ₺");
        ArkaArkaya(yazilar, "TOPLAM TAHSİL EDİLEN", "1.300,50 ₺");
    }

    [Fact]
    public void GelirGider_DevredenGelirGiderVeOranlariYazar()
    {
        Odeme gelir = OdemeOlustur("Ali", "", new DateTime(2026, 3, 5), new OdemeKalemi(1, new Donem(2026, 3), 1000m, 0m));
        List<HesapKalemi> hareketler =
        [
            gelir,
            GiderOlustur(GiderKategorisi.Su, 100m),
            GiderOlustur(GiderKategorisi.Temizlik, 300m)
        ];

        List<string> yazilar = Sayfalar(new GelirGiderRaporu(Ayar, new Donem(2026, 3), 2500m, hareketler)).Single();

        Assert.Contains("Dönem: Mart 2026", yazilar);
        foreach (string kutu in new[] { "2.500,00 ₺", "1.000,00 ₺", "400,00 ₺", "3.100,00 ₺" })
            Assert.Contains(kutu, yazilar);
        ArkaArkaya(yazilar, "Temizlik", "300,00 ₺", "%75,0");
        ArkaArkaya(yazilar, "Su", "100,00 ₺", "%25,0");
        ArkaArkaya(yazilar, "TOPLAM", "1.000,00 ₺", "400,00 ₺");
    }

    [Fact]
    public void BorcluListesi_SayfalaraTasinca_SatirKaybolmazVeBaslikYinelenir()
    {
        List<BorcluDaire> borclular = Enumerable.Range(1, 80)
            .Select(i => new BorcluDaire($"A Blok - {i}", $"Sakin {i}", "0555", 1, 100m, 1m)).ToList();

        List<List<string>> sayfalar = Sayfalar(new BorcluDairelerRaporu(Ayar, new DateTime(2026, 3, 1), borclular));

        Assert.True(sayfalar.Count > 1);
        Assert.All(sayfalar, s => Assert.Contains("Telefon", s));
        Assert.Contains($"Sayfa 1 / {sayfalar.Count}", sayfalar[0]);
        Assert.Contains($"Sayfa {sayfalar.Count} / {sayfalar.Count}", sayfalar[^1]);
        Assert.Equal(borclular.Select(b => b.DaireEtiketi), sayfalar.SelectMany(s => s).Where(y => y.StartsWith("A Blok - ")));
        ArkaArkaya(sayfalar[^1], "TOPLAM", "8.000,00 ₺", "80,00 ₺", "8.080,00 ₺");
    }

    [Fact]
    public void KayitYoksa_AciklamaYazar()
    {
        Assert.Contains("Borcu bulunan daire yoktur.",
            Sayfalar(new BorcluDairelerRaporu(Ayar, DateTime.Today, [])).Single());
        Assert.Contains("Bu dönemde kasa hareketi bulunmuyor.",
            Sayfalar(new GelirGiderRaporu(Ayar, new Donem(2026, 3), 0m, [])).Single());
    }

    [Fact]
    public void KullanicininYazdigiOzelKarakterler_OlduguGibiBasilir()
    {
        const string metin = "A & B [Tutar] {0} <b>";
        Odeme odeme = OdemeOlustur(metin, metin, new DateTime(2026, 3, 5), new OdemeKalemi(1, new Donem(2026, 3), 10m, 0m));

        List<string> yazilar = Sayfalar(new MakbuzRaporu(new ApartmanAyari { ApartmanAdi = metin }, odeme)).Single();

        Assert.Equal(3, yazilar.Count(y => y == metin));
    }

    [Fact]
    public void PdfKaydet_VarOlanDosyayiDegistirir_KilitliDosyayiBozmaz()
    {
        var rapor = new BorcluDairelerRaporu(Ayar, DateTime.Today, []);
        string yol = Path.GetTempFileName();
        try
        {
            File.WriteAllText(yol, "eski");
            using (new FileStream(yol, FileMode.Open, FileAccess.Read, FileShare.Read))
                Assert.Throws<IOException>(() => rapor.PdfKaydet(yol));
            Assert.Equal("eski", File.ReadAllText(yol));

            rapor.PdfKaydet(yol);
            Assert.StartsWith("%PDF-", File.ReadAllText(yol));
        }
        finally
        {
            File.Delete(yol);
        }
    }

    private static Odeme OdemeOlustur(string sakin, string aciklama, DateTime tarih, params OdemeKalemi[] kalemler)
    {
        var odeme = new Odeme(1, 1, tarih, OdemeYontemi.Nakit) { Aciklama = aciklama };
        // Bu alanlar normalde veritabanı katmanında doldurulur, dışarıdan yazılamaz.
        Yaz(odeme, nameof(Odeme.MakbuzNo), "2026-00001");
        Yaz(odeme, nameof(Odeme.SakinAdi), sakin);
        foreach (OdemeKalemi kalem in kalemler)
            odeme.KalemEkle(kalem);
        return odeme;
    }

    private static void Yaz(Odeme odeme, string ozellik, string deger)
        => typeof(Odeme).GetProperty(ozellik)!.SetValue(odeme, deger);

    private static Gider GiderOlustur(GiderKategorisi kategori, decimal tutar)
    {
        var gider = new Gider { Kategori = kategori, Tarih = new DateTime(2026, 3, 8) };
        gider.TutarBelirle(tutar);
        return gider;
    }

    /// <summary>Raporu sayfalara böler ve her sayfadaki yazıları sırasıyla verir.</summary>
    private static List<List<string>> Sayfalar(IRapor rapor)
    {
        using XtraReport belge = rapor.BelgeOlustur();
        belge.CreateDocument();
        return belge.Pages.Select(sayfa =>
        {
            var yazilar = new List<string>();
            var gezgin = new NestedBrickIterator(sayfa.InnerBricks);
            while (gezgin.MoveNext())
            {
                // Sayfalara bölünen tablonun başka sayfaya düşen satırları kırpma alanının dışında kalır.
                RectangleF gorunen = RectangleF.Intersect(gezgin.CurrentBrickRectangle, gezgin.CurrentClipRectangle);
                if (gorunen.Height > 1 && gezgin.CurrentBrick is VisualBrick { Text.Length: > 0 } kutu)
                    yazilar.Add(kutu.Text);
            }
            return yazilar;
        }).ToList();
    }

    private static void ArkaArkaya(List<string> yazilar, params string[] beklenen)
        => Assert.Contains(Enumerable.Range(0, yazilar.Count),
            i => yazilar.Skip(i).Take(beklenen.Length).SequenceEqual(beklenen));
}
