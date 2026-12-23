using ApartmanYonetim.Core.Varliklar;
using ApartmanYonetim.Core.Yardimcilar;

namespace ApartmanYonetim.Core.Servisler;

/// <summary>Aidat listesinin filtreleri; null olan alan dikkate alınmaz.</summary>
public class AidatFiltresi
{
    public Donem? Donem { get; set; }
    public int? BlokId { get; set; }
    public int? SakinId { get; set; }

    /// <summary>true: ödenmiş, false: borcu kalan.</summary>
    public bool? Odendi { get; set; }
}

/// <summary>Bir aidatın belirli bir tarihteki borç görünümü (gecikme bedeli hesaplanmış).</summary>
public class BorcSatiri
{
    public Aidat Aidat { get; }
    public decimal Gecikme { get; }
    public bool Gecikti { get; }

    public BorcSatiri(Aidat aidat, DateTime tarih, decimal aylikOran)
    {
        Aidat = aidat;
        Gecikme = aidat.GecikmeBedeli(tarih, aylikOran);
        Gecikti = aidat.GeciktiMi(tarih);
    }

    public int AidatId => Aidat.Id;
    public string DaireEtiketi => Aidat.DaireEtiketi;
    public string SakinAdi => Aidat.SakinAdi;
    public string DonemAdi => Aidat.Donem.ToString();
    public DateTime SonOdemeTarihi => Aidat.SonOdemeTarihi;
    public decimal Tutar => Aidat.Tutar;
    public decimal Odenen => Aidat.OdenenAnapara;
    public decimal Kalan => Aidat.KalanAnapara;
    public decimal Toplam => Kalan + Gecikme;
    public string DurumAdi => Gecikti ? $"{Aidat.Durum.Aciklama()} (Gecikmiş)" : Aidat.Durum.Aciklama();
}

/// <summary>Bir dairenin toplam borcu (borçlu listesi ve raporu için).</summary>
public record BorcluDaire(string DaireEtiketi, string SakinAdi, string Telefon,
    int BorcluAySayisi, decimal Anapara, decimal Gecikme)
{
    public decimal Toplam => Anapara + Gecikme;
}

/// <summary>Toplu tahakkuk işleminin sonucu.</summary>
public record TahakkukSonucu(Donem Donem, int Eklenen, int Atlanan, decimal ToplamTutar);
