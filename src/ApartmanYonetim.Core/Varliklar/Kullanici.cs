using ApartmanYonetim.Core.Istisnalar;
using ApartmanYonetim.Core.Yardimcilar;

namespace ApartmanYonetim.Core.Varliklar;

/// <summary>Programa giriş yapabilen hesap. Yetkiler alt sınıflarda belirlenir.</summary>
public abstract class Kullanici : Varlik
{
    public const int EnAzParolaUzunlugu = 6;

    private string _kullaniciAdi = string.Empty;

    public string KullaniciAdi
    {
        get => _kullaniciAdi;
        set
        {
            string ad = Dogrulama.ZorunluMetin(value, "Kullanıcı adı", 30).ToLowerInvariant();
            if (ad.Length < 3 || !ad.All(k => char.IsAsciiLetterOrDigit(k) || k is '.' or '_'))
                throw new DogrulamaIstisnasi("Kullanıcı adı",
                    "Kullanıcı adı en az 3 karakter olmalı; harf (a-z), rakam, nokta ve alt çizgi içerebilir.");
            _kullaniciAdi = ad;
        }
    }

    public bool Aktif { get; set; } = true;

    // Parola hiçbir yerde açık olarak tutulmaz; sadece hash ve tuz saklanır.
    internal string ParolaHash { get; private set; } = string.Empty;
    internal string ParolaTuzu { get; private set; } = string.Empty;

    public abstract KullaniciRolu Rol { get; }

    /// <summary>Ekranda gösterilecek ad.</summary>
    public abstract string GorunenAd { get; }

    /// <summary>Kullanıcının verilen modülü açıp açamayacağı; her rol kendi kuralını yazar.</summary>
    public abstract bool YetkisiVarMi(Modul modul);

    /// <summary>Duyuru ekleyip düzenleyebilir mi; değilse duyuruları yalnızca okur.</summary>
    public abstract bool DuyuruYonetebilir { get; }

    /// <summary>Sakinlerin taleplerini yanıtlayabilir mi.</summary>
    public abstract bool TalepYanitlayabilir { get; }

    /// <summary>Hesap bir sakine aitse onun kimliği (yalnızca kendi kayıtlarını görür); değilse null.</summary>
    public abstract int? BagliSakinId { get; }

    public string RolAdi => Rol.Aciklama();
    public string DurumAdi => Aktif ? "Aktif" : "Pasif";

    public void ParolaBelirle(string? parola)
    {
        if (parola is null || parola.Length < EnAzParolaUzunlugu)
            throw new DogrulamaIstisnasi("Parola", $"Parola en az {EnAzParolaUzunlugu} karakter olmalıdır.");
        ParolaTuzu = ParolaYardimcisi.TuzUret();
        ParolaHash = ParolaYardimcisi.Hashle(parola, ParolaTuzu);
    }

    public bool ParolaDogruMu(string parola)
        => ParolaHash.Length > 0 && ParolaYardimcisi.Dogrula(parola, ParolaTuzu, ParolaHash);

    /// <summary>Kayıtlı parola bilgisini veritabanından geri yükler.</summary>
    internal void ParolaBilgisiYukle(string hash, string tuz)
    {
        ParolaHash = hash;
        ParolaTuzu = tuz;
    }

    public override string ToString() => $"{KullaniciAdi} ({RolAdi})";
}
