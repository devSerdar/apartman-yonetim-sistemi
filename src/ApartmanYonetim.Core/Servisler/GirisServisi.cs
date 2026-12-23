using ApartmanYonetim.Core.Arayuzler;
using ApartmanYonetim.Core.Istisnalar;
using ApartmanYonetim.Core.Varliklar;

namespace ApartmanYonetim.Core.Servisler;

/// <summary>Kullanıcı adı ve parola ile oturum açma.</summary>
public class GirisServisi
{
    private readonly IKullaniciRepository _kullanicilar;

    public GirisServisi(IKullaniciRepository kullanicilar)
    {
        _kullanicilar = kullanicilar;
    }

    public Kullanici GirisYap(string kullaniciAdi, string parola)
    {
        if (string.IsNullOrWhiteSpace(kullaniciAdi) || string.IsNullOrEmpty(parola))
            throw new GirisIstisnasi("Kullanıcı adı ve parola giriniz.");

        Kullanici? kullanici = _kullanicilar.AdaGoreGetir(kullaniciAdi);

        // Hangi bilginin yanlış olduğu güvenlik nedeniyle söylenmez.
        if (kullanici is null || !kullanici.ParolaDogruMu(parola))
            throw new GirisIstisnasi("Kullanıcı adı veya parola hatalı.");
        if (!kullanici.Aktif)
            throw new GirisIstisnasi("Hesabınız pasif durumda. Yöneticinize başvurunuz.");
        return kullanici;
    }
}
