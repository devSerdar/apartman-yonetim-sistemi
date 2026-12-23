namespace ApartmanYonetim.Core.Varliklar;

/// <summary>Apartman yöneticisi: "Borçlarım" dışındaki tüm bölümleri kullanır.</summary>
public class YoneticiKullanici : Kullanici
{
    public override KullaniciRolu Rol => KullaniciRolu.Yonetici;

    public override string GorunenAd => "Apartman Yöneticisi";

    public override bool YetkisiVarMi(Modul modul) => modul != Modul.Borclarim;
}
