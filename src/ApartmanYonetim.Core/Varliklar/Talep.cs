using ApartmanYonetim.Core.Istisnalar;
using ApartmanYonetim.Core.Yardimcilar;

namespace ApartmanYonetim.Core.Varliklar;

/// <summary>Sakinin ilettiği arıza, şikayet veya öneri.</summary>
public class Talep : Varlik
{
    private string _baslik = string.Empty;
    private string _aciklama = string.Empty;

    public int SakinId { get; set; }
    public TalepTuru Tur { get; set; }
    public DateTime Tarih { get; set; } = DateTime.Now;

    public string Baslik
    {
        get => _baslik;
        set => _baslik = Dogrulama.ZorunluMetin(value, "Konu", 100);
    }

    public string Aciklama
    {
        get => _aciklama;
        set => _aciklama = Dogrulama.ZorunluMetin(value, "Açıklama", 1000);
    }

    public TalepDurumu Durum { get; private set; } = TalepDurumu.Acik;
    public string Yanit { get; private set; } = string.Empty;
    public DateTime? YanitTarihi { get; private set; }

    public string SakinAdi { get; internal set; } = string.Empty;
    public string DaireEtiketi { get; internal set; } = string.Empty;
    public string TurAdi => Tur.Aciklama();
    public string DurumAdi => Durum.Aciklama();

    /// <summary>Yöneticinin yanıtını işler. Çözüldü durumuna geçmek için yanıt yazılması zorunludur.</summary>
    public void Yanitla(TalepDurumu yeniDurum, string? yanit, DateTime tarih)
    {
        string metin = Dogrulama.IstegeBagliMetin(yanit, "Yanıt", 1000);
        if (yeniDurum == TalepDurumu.Cozuldu && metin.Length == 0)
            throw new DogrulamaIstisnasi("Yanıt", "Talebi çözüldü yapmak için bir yanıt yazınız.");

        Durum = yeniDurum;
        Yanit = metin;
        YanitTarihi = metin.Length == 0 ? null : tarih;
    }

    /// <summary>Kayıtlı durum bilgisini veritabanından geri yükler.</summary>
    internal void DurumYukle(TalepDurumu durum, string yanit, DateTime? yanitTarihi)
    {
        Durum = durum;
        Yanit = yanit;
        YanitTarihi = yanitTarihi;
    }
}
