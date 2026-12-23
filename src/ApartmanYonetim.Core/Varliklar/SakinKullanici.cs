namespace ApartmanYonetim.Core.Varliklar;

/// <summary>Bir sakine bağlı hesap: yalnızca kendi bilgilerini, duyuruları ve taleplerini görür.</summary>
public class SakinKullanici : Kullanici
{
    public int SakinId { get; set; }

    /// <summary>Bağlı sakinin adı; sorguyla birlikte okunur.</summary>
    public string SakinAdi { get; internal set; } = string.Empty;

    public override KullaniciRolu Rol => KullaniciRolu.Sakin;

    public override string GorunenAd => SakinAdi;

    public override bool YetkisiVarMi(Modul modul)
        => modul is Modul.Borclarim or Modul.Duyurular or Modul.Talepler;

    public override bool DuyuruYonetebilir => false;
    public override bool TalepYanitlayabilir => false;
    public override int? BagliSakinId => SakinId;
}
