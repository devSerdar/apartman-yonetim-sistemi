using System.Globalization;
using ApartmanYonetim.Core.Arayuzler;
using ApartmanYonetim.Core.Istisnalar;
using ApartmanYonetim.Core.Varliklar;
using ApartmanYonetim.Core.Yardimcilar;

namespace ApartmanYonetim.Core.Servisler;

/// <summary>Sakin işlemleri. Dairelerin dolu/boş bilgisini de güncel tutar.</summary>
public class SakinServisi
{
    private readonly ISakinRepository _sakinler;
    private readonly IDaireRepository _daireler;
    private readonly IAidatRepository _aidatlar;
    private readonly IIslemYoneticisi _islemler;

    public SakinServisi(ISakinRepository sakinler, IDaireRepository daireler,
        IAidatRepository aidatlar, IIslemYoneticisi islemler)
    {
        _sakinler = sakinler;
        _daireler = daireler;
        _aidatlar = aidatlar;
        _islemler = islemler;
    }

    public Sakin? Getir(int id) => _sakinler.Getir(id);

    public List<Sakin> AktifleriListele() => _sakinler.AktifleriGetir();

    /// <summary>Ad, telefon, e-posta veya daire içinde arar; tip ve durum ile süzer.</summary>
    public List<Sakin> Ara(string? metin, SakinTipi? tip, bool? aktif)
    {
        IEnumerable<Sakin> sonuc = _sakinler.TumunuGetir();
        if (tip is not null)
            sonuc = sonuc.Where(s => s.Tip == tip);
        if (aktif is not null)
            sonuc = sonuc.Where(s => s.Aktif == aktif);
        if (!string.IsNullOrWhiteSpace(metin))
        {
            string aranan = metin.Trim();
            sonuc = sonuc.Where(s => Iceriyor(s.AdSoyad, aranan) || TelefonIceriyor(s.Telefon, aranan)
                || Iceriyor(s.Eposta, aranan) || Iceriyor(s.DaireEtiketi, aranan));
        }
        return sonuc.ToList();
    }

    public void Kaydet(Sakin sakin)
    {
        Daire daire = _daireler.Getir(sakin.DaireId) ?? throw new IsKuraliIstisnasi("Sakin için bir daire seçiniz.");

        bool ayniTipteVar = sakin.Aktif && _sakinler.DaireyeGoreGetir(daire.Id)
            .Any(s => s.Aktif && s.Tip == sakin.Tip && s.Id != sakin.Id);
        if (ayniTipteVar)
            throw new IsKuraliIstisnasi($"{daire.Etiket} dairesinde kayıtlı bir {sakin.Unvan.ToLower(Bicim.Turkce)} zaten var.");

        _islemler.IslemYap(() =>
        {
            int? eskiDaireId = sakin.YeniMi ? null : _sakinler.Getir(sakin.Id)?.DaireId;
            if (sakin.YeniMi)
                _sakinler.Ekle(sakin);
            else
                _sakinler.Guncelle(sakin);

            DaireDurumunuGuncelle(sakin.DaireId);
            if (eskiDaireId is int eski && eski != sakin.DaireId)
                DaireDurumunuGuncelle(eski);
        });
    }

    /// <summary>Sakini silmeden taşındı olarak işaretler; borç ve ödeme geçmişi korunur.</summary>
    public void TasindiYap(int sakinId, DateTime tarih)
    {
        Sakin sakin = _sakinler.Getir(sakinId) ?? throw new IsKuraliIstisnasi("Sakin bulunamadı.");
        sakin.CikisYap(tarih);
        _islemler.IslemYap(() =>
        {
            _sakinler.Guncelle(sakin);
            DaireDurumunuGuncelle(sakin.DaireId);
        });
    }

    /// <summary>
    /// Yanlışlıkla yapılan taşındı işaretini kaldırır. Kayıt <see cref="Kaydet"/> üzerinden yapıldığı için
    /// daireye bu arada aynı tipte biri yerleştiyse reddedilir ve dairenin durumu güncellenir.
    /// </summary>
    public void TasindiGeriAl(int sakinId)
    {
        Sakin sakin = _sakinler.Getir(sakinId) ?? throw new IsKuraliIstisnasi("Sakin bulunamadı.");
        sakin.CikisiGeriAl();
        Kaydet(sakin);
    }

    public void Sil(int sakinId)
    {
        Sakin sakin = _sakinler.Getir(sakinId) ?? throw new IsKuraliIstisnasi("Sakin bulunamadı.");
        if (_aidatlar.SakineGoreGetir(sakinId).Count > 0)
            throw new IsKuraliIstisnasi("Aidat kaydı olan sakin silinemez. Bunun yerine \"Taşındı\" işlemini kullanınız.");

        _islemler.IslemYap(() =>
        {
            _sakinler.Sil(sakinId);
            DaireDurumunuGuncelle(sakin.DaireId);
        });
    }

    private void DaireDurumunuGuncelle(int daireId)
    {
        Daire daire = _daireler.Getir(daireId)!;
        daire.DoluluguGuncelle(_sakinler.DaireyeGoreGetir(daireId));
        _daireler.Guncelle(daire);
    }

    /// <summary>Yalnızca rakam ve boşluk yazıldıysa numaranın boşlukları dikkate alınmadan karşılaştırılır.</summary>
    private static bool TelefonIceriyor(string telefon, string aranan)
        => aranan.All(k => char.IsAsciiDigit(k) || char.IsWhiteSpace(k))
            ? Rakamlar(telefon).Contains(Rakamlar(aranan))
            : Iceriyor(telefon, aranan);

    private static string Rakamlar(string metin) => new(metin.Where(char.IsAsciiDigit).ToArray());

    // Türkçe büyük/küçük harf kurallarıyla (I-ı, İ-i) arama yapar.
    private static bool Iceriyor(string kaynak, string aranan)
        => Bicim.Turkce.CompareInfo.IndexOf(kaynak, aranan, CompareOptions.IgnoreCase) >= 0;
}
