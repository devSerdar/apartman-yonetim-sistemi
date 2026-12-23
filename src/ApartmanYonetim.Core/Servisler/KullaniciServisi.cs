using ApartmanYonetim.Core.Arayuzler;
using ApartmanYonetim.Core.Istisnalar;
using ApartmanYonetim.Core.Varliklar;

namespace ApartmanYonetim.Core.Servisler;

/// <summary>Kullanıcı hesaplarının yönetimi.</summary>
public class KullaniciServisi
{
    private readonly IKullaniciRepository _kullanicilar;

    public KullaniciServisi(IKullaniciRepository kullanicilar)
    {
        _kullanicilar = kullanicilar;
    }

    public List<Kullanici> Listele() => _kullanicilar.TumunuGetir();

    public void Kaydet(Kullanici kullanici)
    {
        Kullanici? ayniAdli = _kullanicilar.AdaGoreGetir(kullanici.KullaniciAdi);
        if (ayniAdli is not null && ayniAdli.Id != kullanici.Id)
            throw new IsKuraliIstisnasi("Bu kullanıcı adı zaten kullanılıyor.");

        if (kullanici is SakinKullanici sakinHesabi)
        {
            if (sakinHesabi.SakinId == 0)
                throw new IsKuraliIstisnasi("Sakin hesabı için bir sakin seçiniz.");
            bool baskaHesapVar = Listele().OfType<SakinKullanici>()
                .Any(k => k.SakinId == sakinHesabi.SakinId && k.Id != kullanici.Id);
            if (baskaHesapVar)
                throw new IsKuraliIstisnasi("Seçilen sakinin zaten bir hesabı var.");
        }

        if (kullanici.YeniMi)
        {
            if (kullanici.ParolaHash.Length == 0)
                throw new IsKuraliIstisnasi("Yeni hesap için parola belirleyiniz.");
            _kullanicilar.Ekle(kullanici);
        }
        else
        {
            if (!kullanici.Aktif)
                SonYoneticiKontrolu(kullanici.Id);
            _kullanicilar.Guncelle(kullanici);
        }
    }

    public void Sil(int id, int oturumdakiKullaniciId)
    {
        if (id == oturumdakiKullaniciId)
            throw new IsKuraliIstisnasi("Oturum açtığınız hesabı silemezsiniz.");
        SonYoneticiKontrolu(id);
        _kullanicilar.Sil(id);
    }

    /// <summary>Yöneticinin, unutulan bir parolayı yenilemesi.</summary>
    public void ParolaSifirla(int id, string yeniParola)
    {
        Kullanici kullanici = Bul(id);
        kullanici.ParolaBelirle(yeniParola);
        _kullanicilar.Guncelle(kullanici);
    }

    /// <summary>Kullanıcının, eski parolasını girerek kendi parolasını değiştirmesi.</summary>
    public void ParolaDegistir(int id, string eskiParola, string yeniParola)
    {
        if (!Bul(id).ParolaDogruMu(eskiParola))
            throw new IsKuraliIstisnasi("Mevcut parola hatalı.");
        ParolaSifirla(id, yeniParola);
    }

    private Kullanici Bul(int id)
        => _kullanicilar.Getir(id) ?? throw new IsKuraliIstisnasi("Kullanıcı bulunamadı.");

    /// <summary>Sistemde en az bir etkin yönetici kalmasını garanti eder.</summary>
    private void SonYoneticiKontrolu(int haricId)
    {
        if (!Listele().Any(k => k is YoneticiKullanici && k.Aktif && k.Id != haricId))
            throw new IsKuraliIstisnasi("Sistemde en az bir aktif yönetici bulunmalıdır.");
    }
}
