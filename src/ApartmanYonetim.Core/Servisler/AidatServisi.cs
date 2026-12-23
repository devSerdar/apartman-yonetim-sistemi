using ApartmanYonetim.Core.Arayuzler;
using ApartmanYonetim.Core.Istisnalar;
using ApartmanYonetim.Core.Varliklar;

namespace ApartmanYonetim.Core.Servisler;

/// <summary>Aidat ayarları, toplu tahakkuk ve borç listeleme.</summary>
public class AidatServisi
{
    private readonly IAidatRepository _aidatlar;
    private readonly ISakinRepository _sakinler;
    private readonly IAyarRepository _ayarlar;
    private readonly IIslemYoneticisi _islemler;

    public AidatServisi(IAidatRepository aidatlar, ISakinRepository sakinler,
        IAyarRepository ayarlar, IIslemYoneticisi islemler)
    {
        _aidatlar = aidatlar;
        _sakinler = sakinler;
        _ayarlar = ayarlar;
        _islemler = islemler;
    }

    /// <summary>Apartman bilgileri veya aidat ayarları kaydedildiğinde tetiklenir.</summary>
    public event EventHandler? AyarlarDegisti;

    public ApartmanAyari AyarGetir() => _ayarlar.Getir();

    public void AyarKaydet(ApartmanAyari ayar)
    {
        _ayarlar.Kaydet(ayar);
        AyarlarDegisti?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Seçilen dönemde oturulan her daireye aidat borcu yazar. O döneme ait borcu
    /// zaten bulunan daireler atlanır; böylece aynı ay iki kez tahakkuk ettirilemez.
    /// </summary>
    public TahakkukSonucu TopluTahakkuk(Donem donem)
    {
        if (donem > Donem.TarihtenOlustur(DateTime.Today).AyEkle(1))
            throw new IsKuraliIstisnasi("En fazla bir sonraki ay için tahakkuk yapılabilir.");

        ApartmanAyari ayar = _ayarlar.Getir();
        DateTime sonOdeme = new(donem.Yil, donem.Ay, ayar.SonOdemeGunu);

        // Bugün kimin oturduğuna değil, o ay kimin oturduğuna bakılır; sonradan taşınanlar da hesaba katılır.
        List<Sakin> sorumlular = _sakinler.TumunuGetir()
            .Where(s => s.DonemdeOturduMu(donem))
            .GroupBy(s => s.DaireId)
            .Select(SorumluyuSec)
            .ToList();
        if (sorumlular.Count == 0)
            throw new IsKuraliIstisnasi($"{donem} döneminde oturulan daire bulunamadı.");

        HashSet<int> borcuOlanlar = _aidatlar.DonemeGoreGetir(donem).Select(a => a.DaireId).ToHashSet();
        List<Aidat> yeniler = sorumlular
            .Where(s => !borcuOlanlar.Contains(s.DaireId))
            .Select(s => new Aidat(s.DaireId, s.Id, donem, ayar.AylikAidat, sonOdeme))
            .ToList();
        if (yeniler.Count == 0)
            throw new IsKuraliIstisnasi($"{donem} dönemi için oturulan tüm dairelere aidat zaten tahakkuk ettirilmiş.");

        _islemler.IslemYap(() => yeniler.ForEach(_aidatlar.Ekle));
        return new TahakkukSonucu(donem, yeniler.Count, sorumlular.Count - yeniler.Count, yeniler.Sum(a => a.Tutar));
    }

    /// <summary>
    /// Bir dairede o ay oturanlardan aidatı ödeyecek tek kişiyi seçer. Sıra: (1) kiracı, yoksa ev sahibi;
    /// (2) aynı tipten birden fazla kişi varsa (ay içinde kiracı değiştiyse) dairede en son oturan, yani
    /// hâlâ oturan ya da en geç çıkan; (3) o da eşitse en son giren.
    /// </summary>
    private static Sakin SorumluyuSec(IEnumerable<Sakin> oturanlar) => oturanlar
        .OrderBy(s => s.AidatSorumlulukSirasi)
        .ThenByDescending(s => s.CikisTarihi ?? DateTime.MaxValue)
        .ThenByDescending(s => s.GirisTarihi)
        .ThenByDescending(s => s.Id)
        .First();

    public List<BorcSatiri> Listele(AidatFiltresi filtre, DateTime tarih)
    {
        IEnumerable<Aidat> aidatlar = _aidatlar.TumunuGetir();
        if (filtre.Donem is Donem donem)
            aidatlar = aidatlar.Where(a => a.Donem == donem);
        if (filtre.BlokId is int blokId)
            aidatlar = aidatlar.Where(a => a.BlokId == blokId);
        if (filtre.SakinId is int sakinId)
            aidatlar = aidatlar.Where(a => a.SakinId == sakinId);
        if (filtre.Odendi is bool odendi)
            aidatlar = aidatlar.Where(a => (a.Durum == OdemeDurumu.Odendi) == odendi);
        return SatirlaraCevir(aidatlar, tarih);
    }

    /// <summary>Dairenin ödenmemiş borçları, en eskisi başta.</summary>
    public List<BorcSatiri> DaireninBorclari(int daireId, DateTime tarih)
        => SatirlaraCevir(_aidatlar.DaireyeGoreGetir(daireId)
            .Where(a => a.Durum != OdemeDurumu.Odendi)
            .OrderBy(a => a.Donem), tarih);

    /// <summary>Tahakkuk yapılmış dönemler, en yenisi başta.</summary>
    public List<Donem> DonemleriListele()
        => _aidatlar.TumunuGetir().Select(a => a.Donem).Distinct().OrderDescending().ToList();

    /// <summary>Borcu olan daireleri, borcu en yüksek olandan başlayarak listeler.</summary>
    public List<BorcluDaire> BorcluDaireler(DateTime tarih)
    {
        Dictionary<int, Sakin> sakinler = _sakinler.TumunuGetir().ToDictionary(s => s.Id);
        return Listele(new AidatFiltresi { Odendi = false }, tarih)
            .GroupBy(b => (b.Aidat.DaireId, b.Aidat.SakinId))
            .Select(g => new BorcluDaire(g.First().DaireEtiketi, g.First().SakinAdi,
                sakinler[g.Key.SakinId].Telefon, g.Count(), g.Sum(b => b.Kalan), g.Sum(b => b.Gecikme)))
            .OrderByDescending(b => b.Toplam)
            .ToList();
    }

    /// <summary>Yanlış tahakkuku geri almak için; ödeme alınmış borç silinemez.</summary>
    public void Sil(int aidatId)
    {
        Aidat aidat = _aidatlar.Getir(aidatId) ?? throw new IsKuraliIstisnasi("Aidat kaydı bulunamadı.");
        if (aidat.Durum != OdemeDurumu.Odenmedi)
            throw new IsKuraliIstisnasi("Ödeme alınmış bir aidat silinemez.");
        _aidatlar.Sil(aidatId);
    }

    private List<BorcSatiri> SatirlaraCevir(IEnumerable<Aidat> aidatlar, DateTime tarih)
    {
        decimal oran = _ayarlar.Getir().AylikGecikmeOrani;
        return aidatlar.Select(a => new BorcSatiri(a, tarih, oran)).ToList();
    }
}
