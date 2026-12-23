using ApartmanYonetim.Core.Istisnalar;
using ApartmanYonetim.Core.Yardimcilar;

namespace ApartmanYonetim.Core.Varliklar;

/// <summary>Bir daireye bağlı kişi. Ev sahibi ve kiracı bu sınıftan türer.</summary>
public abstract class Sakin : Kisi
{
    private DateTime _girisTarihi = DateTime.Today;

    public int DaireId { get; set; }

    /// <summary>Listelerde göstermek için sorguyla birlikte okunur ("A Blok - 3").</summary>
    public string DaireEtiketi { get; internal set; } = string.Empty;

    public DateTime GirisTarihi
    {
        get => _girisTarihi;
        set
        {
            if (CikisTarihi is DateTime cikis && value.Date > cikis)
                throw new DogrulamaIstisnasi("Giriş tarihi", "Giriş tarihi çıkış tarihinden sonra olamaz.");
            _girisTarihi = value.Date;
        }
    }

    /// <summary>Taşınma tarihi; hâlâ oturuyorsa null. Yalnızca <see cref="CikisYap"/> ile değişir.</summary>
    public DateTime? CikisTarihi { get; private set; }

    public bool Aktif => CikisTarihi is null;
    public string DurumAdi => Aktif ? "Aktif" : "Taşındı";

    public abstract SakinTipi Tip { get; }

    /// <summary>
    /// Dairede birden fazla sakin varsa aidatı kimin ödeyeceğini belirler: küçük sıra önceliklidir.
    /// </summary>
    public abstract int AidatSorumlulukSirasi { get; }

    /// <summary>Tipe özel bilginin listede gösterilen hali.</summary>
    public abstract string EkBilgi { get; }

    public override string Unvan => Tip.Aciklama();

    public void CikisYap(DateTime tarih)
    {
        if (!Aktif)
            throw new IsKuraliIstisnasi($"{AdSoyad} zaten taşınmış olarak kayıtlı.");
        if (tarih.Date < GirisTarihi)
            throw new DogrulamaIstisnasi("Çıkış tarihi", "Çıkış tarihi giriş tarihinden önce olamaz.");
        CikisTarihi = tarih.Date;
    }
}
