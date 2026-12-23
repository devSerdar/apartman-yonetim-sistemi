using ApartmanYonetim.Core.Arayuzler;
using ApartmanYonetim.Core.Istisnalar;
using ApartmanYonetim.Core.Varliklar;
using ApartmanYonetim.Core.Yardimcilar;

namespace ApartmanYonetim.Core.Servisler;

/// <summary>Aidat ödemesi alma ve makbuz geçmişi.</summary>
public class TahsilatServisi
{
    private readonly IAidatRepository _aidatlar;
    private readonly IOdemeRepository _odemeler;
    private readonly IAyarRepository _ayarlar;
    private readonly IIslemYoneticisi _islemler;

    public TahsilatServisi(IAidatRepository aidatlar, IOdemeRepository odemeler,
        IAyarRepository ayarlar, IIslemYoneticisi islemler)
    {
        _aidatlar = aidatlar;
        _odemeler = odemeler;
        _ayarlar = ayarlar;
        _islemler = islemler;
    }

    /// <summary>
    /// Tahsilat ekranında seçili gelecek borçlar: en eski borç ve onunla aynı makbuza yazılabilenler.
    /// Dairenin borçları eski kiracı ile ev sahibi arasında bölünmüşse yalnızca en eski borcun sahibininkiler seçilir.
    /// </summary>
    public static List<BorcSatiri> VarsayilanSecim(IReadOnlyCollection<BorcSatiri> borclar)
    {
        BorcSatiri? enEski = borclar.MinBy(b => b.Aidat.Donem);
        return enEski is null ? [] : borclar.Where(b => b.Aidat.AyniMakbuzaYazilabilir(enEski.Aidat)).ToList();
    }

    /// <summary>
    /// Ödemeyi seçilen borçlara en eskisinden başlayarak dağıtır, makbuzu oluşturur ve kaydeder.
    /// Tutar toplam borçtan azsa son borç kısmi ödenmiş olarak kalır.
    /// </summary>
    public Odeme TahsilatYap(IReadOnlyCollection<int> aidatIdleri, decimal tutar,
        OdemeYontemi yontem, DateTime tarih, string aciklama = "")
    {
        if (aidatIdleri.Count == 0)
            throw new IsKuraliIstisnasi("En az bir borç seçiniz.");
        if (tarih.Date > DateTime.Today)
            throw new IsKuraliIstisnasi("Ödeme tarihi bugünden sonra olamaz.");
        tutar = Dogrulama.PozitifTutar(tutar, "Ödeme tutarı");

        // Aynı borç iki kez gönderilirse iki kez tahsil edilmemesi için tekrarlar ayıklanır.
        List<Aidat> borclar = aidatIdleri
            .Distinct()
            .Select(id => _aidatlar.Getir(id) ?? throw new IsKuraliIstisnasi("Seçilen borç bulunamadı."))
            .OrderBy(a => a.Donem)
            .ToList();
        if (!borclar.TrueForAll(borclar[0].AyniMakbuzaYazilabilir))
            throw new IsKuraliIstisnasi("Farklı daire veya sakinlere ait borçlar tek makbuzda tahsil edilemez.");

        decimal oran = _ayarlar.Getir().AylikGecikmeOrani;
        decimal toplamBorc = borclar.Sum(a => a.ToplamBorc(tarih, oran));
        if (tutar > toplamBorc)
            throw new IsKuraliIstisnasi(
                $"Ödeme tutarı ({Bicim.Para(tutar)}) seçilen borç toplamından ({Bicim.Para(toplamBorc)}) fazla olamaz.");

        var odeme = new Odeme(borclar[0].DaireId, borclar[0].SakinId, tarih, yontem) { Aciklama = aciklama };
        var degisenler = new List<Aidat>();
        decimal kalanPara = tutar;
        foreach (Aidat aidat in borclar)
        {
            if (kalanPara == 0)
                break;
            decimal pay = Math.Min(kalanPara, aidat.ToplamBorc(tarih, oran));
            odeme.KalemEkle(aidat.OdemeUygula(pay, tarih, oran));
            degisenler.Add(aidat);
            kalanPara -= pay;
        }

        // Makbuz ve borç güncellemeleri birlikte yazılır; biri başarısız olursa hiçbiri kalmaz.
        _islemler.IslemYap(() =>
        {
            odeme.MakbuzNo = _odemeler.SonrakiMakbuzNo(tarih.Year);
            _odemeler.Ekle(odeme);
            degisenler.ForEach(_aidatlar.Guncelle);
        });
        return _odemeler.Getir(odeme.Id)!;
    }

    public List<Odeme> SonOdemeler(int adet) => _odemeler.TumunuGetir().Take(adet).ToList();

    public List<Odeme> SakininOdemeleri(int sakinId) => _odemeler.SakineGoreGetir(sakinId);
}
