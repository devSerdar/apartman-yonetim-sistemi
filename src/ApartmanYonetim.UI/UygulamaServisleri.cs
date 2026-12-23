using ApartmanYonetim.Core.Servisler;

namespace ApartmanYonetim.UI;

/// <summary>Formların kullandığı servis nesnelerini bir arada taşır.</summary>
public class UygulamaServisleri
{
    public required GirisServisi Giris { get; init; }
    public required KullaniciServisi Kullanicilar { get; init; }
    public required DaireServisi Daireler { get; init; }
    public required SakinServisi Sakinler { get; init; }
    public required AidatServisi Aidatlar { get; init; }
    public required TahsilatServisi Tahsilat { get; init; }
    public required GiderServisi Giderler { get; init; }
    public required DuyuruServisi Duyurular { get; init; }
    public required TalepServisi Talepler { get; init; }
    public required OzetServisi Ozet { get; init; }
    public required RaporServisi Raporlar { get; init; }
}
