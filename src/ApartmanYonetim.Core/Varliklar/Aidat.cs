using ApartmanYonetim.Core.Istisnalar;
using ApartmanYonetim.Core.Yardimcilar;

namespace ApartmanYonetim.Core.Varliklar;

/// <summary>Bir dairenin bir döneme ait aidat borcu.</summary>
/// <remarks>
/// Gecikme kuralı: son ödeme tarihinden sonraki her gün için
/// kalan anapara x (aylık oran / 30) kadar gecikme bedeli işler.
/// Kısmi ödemede önce birikmiş gecikme bedeli, sonra anapara kapanır.
/// </remarks>
public class Aidat : Varlik
{
    private decimal _tutar;

    public int DaireId { get; }

    /// <summary>Borcun tahakkuk ettiği anda aidattan sorumlu olan sakin.</summary>
    public int SakinId { get; }

    public Donem Donem { get; }
    public DateTime SonOdemeTarihi { get; }

    public decimal Tutar
    {
        get => _tutar;
        private set => _tutar = Dogrulama.PozitifTutar(value, "Aidat tutarı");
    }

    /// <summary>Şimdiye kadar anaparadan düşülen toplam.</summary>
    public decimal OdenenAnapara { get; private set; }

    /// <summary>Son ödemede karşılanamayıp sonraki ödemeye kalan gecikme bedeli.</summary>
    public decimal DevredenGecikme { get; private set; }

    public DateTime? SonIslemTarihi { get; private set; }

    // Listelerde göstermek için sorguyla birlikte okunan alanlar.
    public string DaireEtiketi { get; internal set; } = string.Empty;
    public string SakinAdi { get; internal set; } = string.Empty;
    public int BlokId { get; internal set; }

    public Aidat(int daireId, int sakinId, Donem donem, decimal tutar, DateTime sonOdemeTarihi)
    {
        DaireId = daireId;
        SakinId = sakinId;
        Donem = donem;
        Tutar = tutar;
        SonOdemeTarihi = sonOdemeTarihi.Date;
    }

    public decimal KalanAnapara => Tutar - OdenenAnapara;

    public OdemeDurumu Durum
    {
        get
        {
            if (KalanAnapara == 0) return OdemeDurumu.Odendi;
            return SonIslemTarihi is null ? OdemeDurumu.Odenmedi : OdemeDurumu.Kismi;
        }
    }

    /// <summary>İki borcun tek makbuzda tahsil edilebilmesi için dairesi ve borçlusu aynı olmalıdır.</summary>
    public bool AyniMakbuzaYazilabilir(Aidat diger) => DaireId == diger.DaireId && SakinId == diger.SakinId;

    public bool GeciktiMi(DateTime tarih) => Durum != OdemeDurumu.Odendi && tarih.Date > SonOdemeTarihi;

    /// <summary>Verilen tarih itibarıyla ödenmesi gereken gecikme bedeli.</summary>
    public decimal GecikmeBedeli(DateTime tarih, decimal aylikOran)
    {
        if (Durum == OdemeDurumu.Odendi)
            return 0;

        // Bedel, son ödeme tarihinden veya (sonrasında kısmi ödeme yapıldıysa) o ödemeden itibaren işler.
        DateTime baslangic = SonOdemeTarihi;
        if (SonIslemTarihi is DateTime sonIslem && sonIslem > baslangic)
            baslangic = sonIslem;

        int gun = Math.Max(0, (tarih.Date - baslangic).Days);
        decimal yeniBedel = KalanAnapara * aylikOran / 100m / 30m * gun;
        return DevredenGecikme + Math.Round(yeniBedel, 2, MidpointRounding.AwayFromZero);
    }

    public decimal ToplamBorc(DateTime tarih, decimal aylikOran)
        => KalanAnapara + GecikmeBedeli(tarih, aylikOran);

    /// <summary>Borca ödeme uygular ve makbuza yazılacak kalemi döndürür.</summary>
    public OdemeKalemi OdemeUygula(decimal odenen, DateTime tarih, decimal aylikOran)
    {
        odenen = Dogrulama.PozitifTutar(odenen, "Ödeme tutarı");
        if (Durum == OdemeDurumu.Odendi)
            throw new IsKuraliIstisnasi($"{Donem} aidatı zaten ödenmiş.");
        if (SonIslemTarihi is DateTime sonIslem && tarih.Date < sonIslem)
            throw new IsKuraliIstisnasi($"Ödeme tarihi, {Donem} aidatının son ödemesinden ({Bicim.Tarih(sonIslem)}) önce olamaz.");

        decimal gecikme = GecikmeBedeli(tarih, aylikOran);
        if (odenen > KalanAnapara + gecikme)
            throw new IsKuraliIstisnasi($"Ödeme, {Donem} borcundan fazla olamaz.");

        decimal gecikmePayi = Math.Min(odenen, gecikme);
        decimal anaparaPayi = odenen - gecikmePayi;

        DevredenGecikme = gecikme - gecikmePayi;
        OdenenAnapara += anaparaPayi;
        SonIslemTarihi = tarih.Date;
        return new OdemeKalemi(Id, Donem, anaparaPayi, gecikmePayi);
    }

    /// <summary>Kayıtlı ödeme bilgisini veritabanından geri yükler.</summary>
    internal void OdemeBilgisiYukle(decimal odenenAnapara, decimal devredenGecikme, DateTime? sonIslemTarihi)
    {
        OdenenAnapara = odenenAnapara;
        DevredenGecikme = devredenGecikme;
        SonIslemTarihi = sonIslemTarihi;
    }

    public override string ToString() => $"{DaireEtiketi} / {Donem}: {Bicim.Para(Tutar)}";
}
