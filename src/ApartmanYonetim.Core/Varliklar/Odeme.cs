using ApartmanYonetim.Core.Yardimcilar;

namespace ApartmanYonetim.Core.Varliklar;

/// <summary>Bir sakinden yapılan tahsilat (makbuz). Tutarı, kalemlerinin toplamıdır.</summary>
public class Odeme : HesapKalemi
{
    private readonly List<OdemeKalemi> _kalemler = [];

    public string MakbuzNo { get; internal set; } = string.Empty;
    public int DaireId { get; }
    public int SakinId { get; }
    public OdemeYontemi Yontem { get; }

    public string DaireEtiketi { get; internal set; } = string.Empty;
    public string SakinAdi { get; internal set; } = string.Empty;

    /// <summary>Dışarıya salt okunur verilir; ekleme yalnızca <see cref="KalemEkle"/> ile yapılır.</summary>
    public IReadOnlyList<OdemeKalemi> Kalemler => _kalemler;

    public Odeme(int daireId, int sakinId, DateTime tarih, OdemeYontemi yontem)
    {
        DaireId = daireId;
        SakinId = sakinId;
        Tarih = tarih;
        Yontem = yontem;
    }

    public string YontemAdi => Yontem.Aciklama();
    public string DonemOzeti => string.Join(", ", _kalemler.Select(k => k.Donem));

    public void KalemEkle(OdemeKalemi kalem)
    {
        _kalemler.Add(kalem);
        Tutar = _kalemler.Sum(k => k.Toplam);
    }

    public override decimal BakiyeEtkisi => Tutar;
    public override string Baslik => $"Aidat tahsilatı - {DaireEtiketi}";
}
