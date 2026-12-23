using ApartmanYonetim.Core.Yardimcilar;

namespace ApartmanYonetim.Core.Varliklar;

/// <summary>Dairede kira sözleşmesiyle oturan kişi.</summary>
public class Kiraci : Sakin
{
    public DateTime? SozlesmeBitisTarihi { get; set; }

    public override SakinTipi Tip => SakinTipi.Kiraci;

    /// <summary>Dairede kiracı varsa aidatı önce o öder.</summary>
    public override int AidatSorumlulukSirasi => 1;

    public override string EkBilgi =>
        SozlesmeBitisTarihi is DateTime bitis ? $"Sözleşme: {Bicim.Tarih(bitis)}" : "-";
}
