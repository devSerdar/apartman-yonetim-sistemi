using System.Net.Mail;
using ApartmanYonetim.Core.Istisnalar;

namespace ApartmanYonetim.Core.Yardimcilar;

/// <summary>Varlık sınıflarının özelliklerinde kullanılan ortak doğrulama metotları.</summary>
public static class Dogrulama
{
    public static string ZorunluMetin(string? deger, string alanAdi, int enFazla = 100)
    {
        string metin = (deger ?? string.Empty).Trim();
        if (metin.Length == 0)
            throw new DogrulamaIstisnasi(alanAdi, $"{alanAdi} boş bırakılamaz.");
        if (metin.Length > enFazla)
            throw new DogrulamaIstisnasi(alanAdi, $"{alanAdi} en fazla {enFazla} karakter olabilir.");
        return metin;
    }

    public static string IstegeBagliMetin(string? deger, string alanAdi, int enFazla = 500)
    {
        string metin = (deger ?? string.Empty).Trim();
        if (metin.Length > enFazla)
            throw new DogrulamaIstisnasi(alanAdi, $"{alanAdi} en fazla {enFazla} karakter olabilir.");
        return metin;
    }

    public static decimal PozitifTutar(decimal deger, string alanAdi)
    {
        if (deger <= 0)
            throw new DogrulamaIstisnasi(alanAdi, $"{alanAdi} sıfırdan büyük olmalıdır.");
        // Kuruştan küçük birim olmadığı için iki basamağa yuvarlanır.
        return Math.Round(deger, 2, MidpointRounding.AwayFromZero);
    }

    public static int Aralik(int deger, int enAz, int enFazla, string alanAdi)
    {
        if (deger < enAz || deger > enFazla)
            throw new DogrulamaIstisnasi(alanAdi, $"{alanAdi} {enAz} ile {enFazla} arasında olmalıdır.");
        return deger;
    }

    /// <summary>Saat bilgisini atar; tarih verilen günler arasında (uçlar dahil) değilse hata verir.</summary>
    public static DateTime TarihAraligi(DateTime deger, DateTime enErken, DateTime enGec, string alanAdi)
    {
        if (deger.Date < enErken || deger.Date > enGec)
            throw new DogrulamaIstisnasi(alanAdi,
                $"{alanAdi} {Bicim.Tarih(enErken)} ile {Bicim.Tarih(enGec)} arasında olmalıdır.");
        return deger.Date;
    }

    /// <summary>Telefonu "0555 123 45 67" biçimine çevirir; 0 ile başlayan 11 hane değilse hata verir.</summary>
    public static string Telefon(string? deger)
    {
        string rakamlar = new((deger ?? string.Empty).Where(char.IsAsciiDigit).ToArray());
        if (rakamlar.Length == 10)
            rakamlar = "0" + rakamlar;
        if (rakamlar.Length != 11 || rakamlar[0] != '0')
            throw new DogrulamaIstisnasi("Telefon", "Telefon numarası 0 ile başlayan 11 haneli olmalıdır.");
        return $"{rakamlar[..4]} {rakamlar[4..7]} {rakamlar[7..9]} {rakamlar[9..]}";
    }

    /// <summary>E-posta isteğe bağlıdır; doluysa biçimi kontrol edilir.</summary>
    public static string Eposta(string? deger)
    {
        string metin = IstegeBagliMetin(deger, "E-posta", 100);
        if (metin.Length > 0 && (!MailAddress.TryCreate(metin, out MailAddress? adres) || adres.Address != metin))
            throw new DogrulamaIstisnasi("E-posta", "E-posta adresi geçerli değil.");
        return metin;
    }
}
