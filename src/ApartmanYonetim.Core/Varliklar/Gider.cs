using ApartmanYonetim.Core.Yardimcilar;

namespace ApartmanYonetim.Core.Varliklar;

/// <summary>Apartman için yapılan bir harcama.</summary>
public class Gider : HesapKalemi
{
    public GiderKategorisi Kategori { get; set; }

    public string KategoriAdi => Kategori.Aciklama();

    public void TutarBelirle(decimal tutar) => Tutar = tutar;

    public override decimal BakiyeEtkisi => -Tutar;

    public override string Baslik =>
        Aciklama.Length == 0 ? KategoriAdi : $"{KategoriAdi} - {Aciklama}";
}
