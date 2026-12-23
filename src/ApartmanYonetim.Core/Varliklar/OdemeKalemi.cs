namespace ApartmanYonetim.Core.Varliklar;

/// <summary>Makbuzun bir satırı: hangi aidata ne kadar anapara ve gecikme bedeli ödendiği.</summary>
public class OdemeKalemi : Varlik
{
    public int AidatId { get; }
    public Donem Donem { get; }
    public decimal AnaparaPayi { get; }
    public decimal GecikmePayi { get; }
    public decimal Toplam => AnaparaPayi + GecikmePayi;

    public OdemeKalemi(int aidatId, Donem donem, decimal anaparaPayi, decimal gecikmePayi)
    {
        AidatId = aidatId;
        Donem = donem;
        AnaparaPayi = anaparaPayi;
        GecikmePayi = gecikmePayi;
    }
}
