using ApartmanYonetim.Core.Yardimcilar;

namespace ApartmanYonetim.Core.Varliklar;

/// <summary>Dairenin sahibi.</summary>
public class EvSahibi : Sakin
{
    private string _tapuNo = string.Empty;

    public string TapuNo
    {
        get => _tapuNo;
        set => _tapuNo = Dogrulama.IstegeBagliMetin(value, "Tapu no", 30);
    }

    public override SakinTipi Tip => SakinTipi.EvSahibi;

    /// <summary>Ev sahibi, dairede kiracı yoksa aidattan sorumludur.</summary>
    public override int AidatSorumlulukSirasi => 2;

    public override string EkBilgi => TapuNo.Length == 0 ? "-" : $"Tapu: {TapuNo}";
}
